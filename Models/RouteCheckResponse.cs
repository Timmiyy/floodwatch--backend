namespace FloodWatch_Backend.Models;

public class RouteCheckResponse
{
    public bool Safe { get; set; }
    public List<FloodWarning> Warnings { get; set; } = [];
}

public class FloodWarning
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime ReportedAt { get; set; }
    public int ConfirmationCount { get; set; }
}
