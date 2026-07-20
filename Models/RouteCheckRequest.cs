namespace FloodWatch_Backend.Models;

public class RouteCheckRequest
{
    public double StartLatitude { get; set; }
    public double StartLongitude { get; set; }
    public double DestinationLatitude { get; set; }
    public double DestinationLongitude { get; set; }
}
