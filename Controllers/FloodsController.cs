using FloodWatch_Backend.Data;
using FloodWatch_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloodWatch_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloodsController : ControllerBase
{
    private readonly FloodWatchDbContext _context;

    public FloodsController(FloodWatchDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FloodReport>>> GetFloodReports()
    {
        var reports = await _context.FloodReports
            .OrderByDescending(report => report.ReportedAt)
            .ToListAsync();

        return Ok(reports);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FloodReport>> GetFloodReport(int id)
    {
        var report = await _context.FloodReports.FindAsync(id);
        if (report is null)
        {
            return NotFound();
        }

        return Ok(report);
    }

    [HttpGet("nearby")]
    public async Task<ActionResult<IEnumerable<FloodReport>>> GetNearbyReports(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radius)
    {
        if (radius <= 0)
        {
            return BadRequest("Radius must be greater than zero.");
        }

        var reports = await _context.FloodReports
            .Where(report => DistanceInMeters(latitude, longitude, report.Latitude, report.Longitude) <= radius)
            .OrderBy(report => report.ReportedAt)
            .ToListAsync();

        return Ok(reports);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FloodReport>> CreateFloodReport([FromForm] CreateFloodReportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest("Description is required.");
        }

        if (request.Latitude < -90 || request.Latitude > 90 || request.Longitude < -180 || request.Longitude > 180)
        {
            return BadRequest("Latitude and longitude must be valid geographical coordinates.");
        }

        var report = new FloodReport
        {
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Description = request.Description,
            Severity = request.Severity,
            IsCurrentLocation = request.IsCurrentLocation,
            ImageUrl = request.Image?.FileName ?? string.Empty,
            ConfirmationCount = 0,
            ReportedAt = DateTime.UtcNow
        };

        _context.FloodReports.Add(report);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFloodReport), new { id = report.Id }, report);
    }

    [HttpPut("{id:int}/confirm")]
    public async Task<IActionResult> ConfirmFloodReport(int id)
    {
        var report = await _context.FloodReports.FindAsync(id);
        if (report is null)
        {
            return NotFound();
        }

        report.ConfirmationCount++;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static double DistanceInMeters(double lat1, double lon1, double lat2, double lon2)
    {
        var earthRadius = 6371000d;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadius * c;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180d;
    }
}
