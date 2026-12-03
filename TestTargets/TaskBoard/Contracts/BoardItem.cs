using System.Text.Json.Serialization;

namespace TestTargets.TaskBoard.Contracts;

public sealed record BoardItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string Title);
