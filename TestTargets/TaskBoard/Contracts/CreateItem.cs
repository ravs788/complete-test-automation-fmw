using System.Text.Json.Serialization;

namespace TestTargets.TaskBoard.Contracts;

public sealed record CreateItem([property: JsonPropertyName("title")] string Title);
