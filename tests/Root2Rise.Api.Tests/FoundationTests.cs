using Root2Rise.Api.Data;
using Root2Rise.Api.Services;

namespace Root2Rise.Api.Tests;

public sealed class FoundationTests
{
    private static CatalogPlant Catalog() => new() { Name = "Basil", SoilMix = "Draining mix", PotSize = "20 cm", PlantingSeason = "Spring" };

    [Fact]
    public void LowLightIsNotSuitable()
    {
        Assert.StartsWith("Not suitable", GardenGuidance.Suitability(Catalog(), 2, "Balcony"));
    }

    [Fact]
    public void PartialLightReturnsAdjustmentAdvice()
    {
        Assert.StartsWith("Suitable with adjustments", GardenGuidance.Suitability(Catalog(), 4, "Balcony"));
    }

    [Fact]
    public void AdequateLightIsSuitable()
    {
        Assert.StartsWith("Suitable:", GardenGuidance.Suitability(Catalog(), 7, "Balcony"));
    }

    [Fact]
    public void AssistantDoesNotPretendToBeAnExternalAi()
    {
        var response = GardenGuidance.AssistantReply("What should I do?", []);
        Assert.Contains("local Root2Rise gardening guide", response);
    }

    [Fact]
    public void AssistantWateringAnswerUsesSavedPlantContext()
    {
        var plant = new Plant { Nickname = "Window basil" };
        var response = GardenGuidance.AssistantReply("Should I water today?", [plant]);
        Assert.Contains("Window basil", response);
        Assert.Contains("soil", response);
    }

    [Fact]
    public void AssistantDiseaseAnswerMarksDiagnosisAsDemonstrationOnly()
    {
        var response = GardenGuidance.AssistantReply("What are these disease symptoms?", []);
        Assert.Contains("demonstration-only", response);
        Assert.Contains("pesticide", response);
    }

    [Fact]
    public void AssistantCanRespondInArabic()
    {
        var response = GardenGuidance.AssistantReply("متى أروي النبات؟", [], arabic: true);
        Assert.Contains("رطوبة التربة", response);
    }
}
