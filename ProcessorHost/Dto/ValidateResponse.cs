namespace ProcessorHost.Dto;

public class ValidateResponse
{
    public bool IsValid { get; set; } = true;

    public int ValidPercentage { get; set; } = 100;

    public Dictionary<string, string> Errors { get; set; } = new ();
}