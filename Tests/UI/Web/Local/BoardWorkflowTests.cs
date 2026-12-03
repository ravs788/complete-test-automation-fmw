using Core.Reporting;
using Core.Ui;
using Pages.TaskBoard;
using Tests.Fixtures.Local;
using Tests.Infrastructure;
using TestTargets.TaskBoard.Contracts;

namespace Tests.UI.Web.Local;

[ReportSuite("UI Web", "Local task board", "API and UI")]
[ReportTags("local", "ui", "task-board")]
[Trait("Category", "local")]
public class BoardWorkflowTests : LocalTestBase
{
    [Theory]
    [InlineData("playwright", "httpclient")]
    [InlineData("playwright", "playwright")]
    [InlineData("selenium", "httpclient")]
    [InlineData("selenium", "playwright")]
    public Task Items_Should_BeSharedBetweenApiAndUi(string ui, string http) => RunAsync(async () =>
    {
        // Arrange: API data must appear in the independently controlled browser.
        await using var client = await CreateClientAsync(http);
        var seeded = await client.PostAsync<BoardItem>("api/items", new CreateItem("from API"));
        Assert.NotNull(seeded);
        var browser = Environment.GetEnvironmentVariable("BROWSER") ?? "chrome";
        var headless = string.Equals(Environment.GetEnvironmentVariable("HEADLESS"), "true", StringComparison.OrdinalIgnoreCase);
        await using var driver = await LocalProviders.Ui(ui).LaunchAsync(new UiLaunchOptions(browser, headless));
        await using var session = await driver.NewSessionAsync(new UiSessionOptions(Target.BaseUrl, 5_000));
        var page = new BoardPage(session);

        // Act & Assert: use the same observable scenario for all four adapter combinations.
        await page.OpenAsync();
        await Ui.Expect(page.ItemTitles).ToHaveTextAsync(["from API"]);
        await page.AddAsync("from UI & <plain text>");
        await Ui.Expect(page.ItemTitles).ToHaveTextAsync(["from API", "from UI & <plain text>"]);
        Assert.Equal(["from API", "from UI & <plain text>"], (await client.GetAsync<BoardItem[]>("api/items"))!.Select(item => item.Title));

        // Act & Assert: UI deletion must persist in the API, not only remove a DOM node.
        await page.RemoveAsync("from API");
        await Ui.Expect(page.ItemTitles).ToHaveTextAsync(["from UI & <plain text>"]);
        Assert.Equal(404, (await client.SendRawAsync("GET", $"api/items/{seeded.Id}")).Status);
        Assert.Equal("from UI & <plain text>", Assert.Single((await client.GetAsync<BoardItem[]>("api/items"))!).Title);
    });
}
