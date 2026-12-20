using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class HomeViewModel
{
    public List<Category> Categories { get; set; } = [];

    public List<Product> NewArrivals { get; set; } = [];

    public List<Product> SaleProducts { get; set; } = [];

    public List<Product> WomenProducts { get; set; } = [];

    public List<Product> MenProducts { get; set; } = [];

    public List<OutfitBundle> OutfitBundles { get; set; } = [];
}