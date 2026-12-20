using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class OutfitBundleListViewModel
{
    public List<OutfitBundle> Bundles { get; set; } = [];

    public FashionAudience? Audience { get; set; }

    public FashionOccasion? Occasion { get; set; }

    public FashionSeason? Season { get; set; }
}

public class OutfitBundleDetailsViewModel
{
    public OutfitBundle Bundle { get; set; } = null!;
}