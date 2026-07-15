namespace FloodWatch_Backend.Models;

public class FloodReport
{
    public int Id { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public int ConfirmationCount { get; set; }
    public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
    public bool IsCurrentLocation { get; set; }
}
