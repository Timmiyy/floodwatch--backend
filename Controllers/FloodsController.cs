using FloodWatch_Backend.Data;
using FloodWatch_Backend.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FloodWatch_Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloodsController : ControllerBase
{
    private readonly FloodWatchDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public FloodsController(FloodWatchDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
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
        if (!IsValidCoordinate(latitude, longitude))
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Latitude and longitude must be valid coordinates.",
                Details = "Provide coordinates within the valid geographic range."
            });
        }

        if (radius <= 0)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Radius must be greater than zero.",
                Details = "Choose a positive distance in meters."
            });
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
            return BadRequest(new ApiErrorResponse
            {
                Message = "Description is required.",
                Details = "Please describe the flooded area before submitting the report."
            });
        }

        if (!IsValidCoordinate(request.Latitude, request.Longitude))
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Latitude and longitude must be valid geographical coordinates.",
                Details = "Check the selected location before submitting."
            });
        }

        var imageUrl = string.Empty;
        if (request.Image is { Length: > 0 })
        {
            imageUrl = await SaveImageAsync(request.Image);
        }

        var report = new FloodReport
        {
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Description = request.Description.Trim(),
            Severity = request.Severity,
            IsCurrentLocation = request.IsCurrentLocation,
            ImageUrl = imageUrl,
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

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(image.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }

    private static double DistanceInMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadius = 6371000d;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadius * c;
    }

    private static bool IsValidCoordinate(double latitude, double longitude)
    {
        return latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
    }

    private static double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180d;
    }
}
