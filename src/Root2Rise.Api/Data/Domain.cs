using Microsoft.AspNetCore.Identity;

namespace Root2Rise.Api.Data;

public sealed class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public string PreferredLanguage { get; set; } = "en";
    public string ExperienceLevel { get; set; } = "Beginner";
    public string? Location { get; set; }
    public int? DailyCareMinutes { get; set; }
    public bool HasCompletedOnboarding { get; set; }
    public List<Garden> Gardens { get; set; } = [];
    public List<Plant> Plants { get; set; } = [];
}

public sealed class Garden
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Name { get; set; } = "";
    public string SpaceType { get; set; } = "Balcony";
    public double AreaSquareMeters { get; set; }
    public int SunlightHours { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Plant> Plants { get; set; } = [];
}

public sealed class CatalogPlant
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ScientificName { get; set; } = "";
    public string Category { get; set; } = "Herbs";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
    public string Sunlight { get; set; } = "";
    public string Watering { get; set; } = "";
    public string SoilMix { get; set; } = "";
    public string PotSize { get; set; } = "";
    public string PlantingSeason { get; set; } = "";
    public string Difficulty { get; set; } = "Easy";
    public string Diseases { get; set; } = "";
    public string Pests { get; set; } = "";
    public string Prevention { get; set; } = "";
    public string Treatment { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Plant
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int GardenId { get; set; }
    public int CatalogPlantId { get; set; }
    public string Nickname { get; set; } = "";
    public DateTime PlantedAt { get; set; } = DateTime.UtcNow;
    public string GrowthStage { get; set; } = "Seedling";
    public int? HealthScore { get; set; }
    public string HealthStatus { get; set; } = "Needs check-in";
    public DateTime? NextWatering { get; set; }
    public CatalogPlant? Catalog { get; set; }
    public List<CareRecord> CareRecords { get; set; } = [];
    public List<HealthRecord> HealthRecords { get; set; } = [];
    public List<HarvestRecord> Harvests { get; set; } = [];
    public List<DiagnosisRecord> Diagnoses { get; set; } = [];
}

public sealed class CareRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int PlantId { get; set; }
    public string Type { get; set; } = "Watering";
    public string Title { get; set; } = "";
    public DateTime DueAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }
    public string? Amount { get; set; }
}

public sealed class HealthRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int PlantId { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public int HealthScore { get; set; }
    public string Status { get; set; } = "Healthy";
    public string? Symptoms { get; set; }
    public string? GrowthNote { get; set; }
    public string? PhotoName { get; set; }
}

public sealed class HarvestRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int PlantId { get; set; }
    public DateTime HarvestedAt { get; set; } = DateTime.UtcNow;
    public double Quantity { get; set; }
    public string Unit { get; set; } = "g";
    public string? Notes { get; set; }
}

public sealed class DiagnosisRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int PlantId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string DemoLabel { get; set; } = "DEMO DATA — not a diagnosis";
    public string DemoIssue { get; set; } = "Leaf spot (demonstration)";
    public string Symptoms { get; set; } = "";
    public string Guidance { get; set; } = "";
    public string Status { get; set; } = "For demonstration";
}

public sealed class AppNotification
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string Category { get; set; } = "Care";
    public DateTime DueAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public int? PlantId { get; set; }
}

public sealed class PushSubscription
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Endpoint { get; set; } = "";
    public string P256dh { get; set; } = "";
    public string Auth { get; set; } = "";
}

public sealed class KnowledgeEntry
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "Plant";
    public string Content { get; set; } = "";
    public string? ArabicTitle { get; set; }
    public string? ArabicContent { get; set; }
    public bool IsPublished { get; set; } = true;
}

public sealed class CalendarEntry
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Season { get; set; } = "Spring";
    public int Month { get; set; } = 3;
    public string Description { get; set; } = "";
    public int? CatalogPlantId { get; set; }
}
