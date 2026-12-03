using Core.Reporting;
using Tests.Infrastructure;
using TestTargets.TaskBoard.Contracts;

namespace Tests.Api.Local;

[ReportSuite("API", "Local task board", "CRUD")]
[ReportTags("local", "api", "task-board")]
[Trait("Category", "local")]
public class BoardApiTests : LocalTestBase
{
    [Theory]
    [InlineData("httpclient")]
    [InlineData("playwright")]
    public Task Items_Should_PersistAndDelete_ThroughEachTransport(string transport) => RunAsync(async () =>
    {
        // Arrange
        await using var client = await CreateClientAsync(transport);
        Assert.Empty((await client.GetAsync<BoardItem[]>("api/items"))!);

        // Act
        var created = await client.PostAsync<BoardItem>("api/items", new CreateItem("  milk & <bread>  "));

        // Assert
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("milk & <bread>", created.Title);
        Assert.Equal(created, await client.GetAsync<BoardItem>($"api/items/{created.Id}"));
        Assert.Equal(created, Assert.Single((await client.GetAsync<BoardItem[]>("api/items"))!));

        // Act & Assert
        Assert.Equal(204, await client.DeleteAsync($"api/items/{created.Id}"));
        Assert.Equal(404, (await client.SendRawAsync("GET", $"api/items/{created.Id}")).Status);
        Assert.Equal(404, (await client.SendRawAsync("DELETE", $"api/items/{created.Id}")).Status);
        Assert.Empty((await client.GetAsync<BoardItem[]>("api/items"))!);
    });

    [Theory]
    [InlineData("httpclient")]
    [InlineData("playwright")]
    public Task Items_Should_RejectInvalidTitles_WithoutChangingState(string transport) => RunAsync(async () =>
    {
        // Arrange
        await using var client = await CreateClientAsync(transport);

        // Act & Assert
        foreach (var title in new[] { "", " ", new string('x', 201) })
        {
            Assert.Equal(400, (await client.SendRawAsync("POST", "api/items", new CreateItem(title))).Status);
        }
        Assert.Empty((await client.GetAsync<BoardItem[]>("api/items"))!);
    });
}
