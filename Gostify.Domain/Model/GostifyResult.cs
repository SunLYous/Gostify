namespace Gostify.Domain.Model;

public class GostifyServiceResult
{
    public bool IsValid { get; set; } = true;

    public int ValidPercentage { get; set; } = 100;

    public Dictionary<string, object> Errors { get; set; } = new ();
}