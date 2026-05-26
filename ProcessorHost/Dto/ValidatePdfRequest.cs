using System.Text.Json.Serialization;

namespace ProcessorHost.Dto;

public class ValidatePdfRequest
{
    [JsonIgnore]
    public IFormFile File { get; set; } = default!;

    [JsonPropertyName("gostType")]
    public string GostType { get; set; } = string.Empty;
}