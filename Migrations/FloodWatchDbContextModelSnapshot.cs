using FloodWatch_Backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FloodWatch_Backend.Migrations;

[DbContext(typeof(FloodWatchDbContext))]
[Migration("20260717120000_InitialCreate")]
partial class FloodWatchDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.5");

        modelBuilder.Entity("FloodWatch_Backend.Models.FloodReport", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            b.Property<int>("ConfirmationCount")
                .HasColumnType("int");

            b.Property<string>("Description")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");

            b.Property<string>("ImageUrl")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");

            b.Property<bool>("IsCurrentLocation")
                .HasColumnType("bit");

            b.Property<double>("Latitude")
                .HasColumnType("float");

            b.Property<double>("Longitude")
                .HasColumnType("float");

            b.Property<DateTime>("ReportedAt")
                .HasColumnType("datetime2");

            b.Property<string>("Severity")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.HasKey("Id");

            b.ToTable("FloodReports");
        });
    }
}
