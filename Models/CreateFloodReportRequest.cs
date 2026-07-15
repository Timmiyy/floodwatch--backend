using Microsoft.AspNetCore.Http;

namespace FloodWatch_Backend.Models;

public class CreateFloodReportRequest
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Description { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public bool IsCurrentLocation { get; set; }
    public IFormFile? Image { get; set; }
}
