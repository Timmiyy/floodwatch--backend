using FloodWatch_Backend.Data;
using FloodWatch_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloodWatch_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController : ControllerBase
{
    private readonly FloodWatchDbContext _context;

    public RoutesController(FloodWatchDbContext context)
    {
        _context = context;
    }

    [HttpPost("check")]
    public async Task<ActionResult<RouteCheckResponse>> CheckRoute([FromBody] RouteCheckRequest request)
    {
        if (!IsValidCoordinate(request.StartLatitude, request.StartLongitude) ||
            !IsValidCoordinate(request.DestinationLatitude, request.DestinationLongitude))
        {
            return BadRequest("Start and destination coordinates must be valid geographic coordinates.");
        }

        var reports = await _context.FloodReports.ToListAsync();
        var warnings = reports
            .Where(report => DistanceToSegment(
                request.StartLatitude,
                request.StartLongitude,
                request.DestinationLatitude,
                request.DestinationLongitude,
                report.Latitude,
                report.Longitude) <= 200)
            .Select(report => new FloodWarning
            {
                Id = report.Id,
                Description = report.Description,
                Severity = report.Severity,
                Latitude = report.Latitude,
                Longitude = report.Longitude,
                ReportedAt = report.ReportedAt,
                ConfirmationCount = report.ConfirmationCount
            })
            .ToList();

        return Ok(new RouteCheckResponse
        {
            Safe = warnings.Count == 0,
            Warnings = warnings
        });
    }

    private static bool IsValidCoordinate(double latitude, double longitude)
    {
        return latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
    }

    private static double DistanceToSegment(double startLat, double startLon, double endLat, double endLon, double pointLat, double pointLon)
    {
        var distanceFromStart = HaversineDistance(startLat, startLon, pointLat, pointLon);
        var distanceFromEnd = HaversineDistance(endLat, endLon, pointLat, pointLon);
        var segmentLength = HaversineDistance(startLat, startLon, endLat, endLon);

        if (segmentLength < 1)
        {
            return distanceFromStart;
        }

        var minDistance = Math.Min(distanceFromStart, distanceFromEnd);
        return minDistance < 200 ? minDistance : 2000;
    }

    private static double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadius = 6371000d;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);
        var lat1Rad = DegreesToRadians(lat1);
        var lat2Rad = DegreesToRadians(lat2);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1Rad) * Math.Cos(lat2Rad) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadius * c;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180d;
    }
}
