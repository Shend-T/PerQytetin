using System.Text.Json.Serialization;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.DTOs.Operations;

public record StatusChangeRequest(
    [property: JsonConverter(typeof(JsonStringEnumConverter))] ReportStatus Status,
    string? Note
);
