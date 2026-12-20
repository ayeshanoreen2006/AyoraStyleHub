using AyoraStyleHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        foreach (var roleName in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(roleName));
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        var adminName = configuration["SeedAdmin:FullName"] ??
                        "AyoraStyleHub Admin";

        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword))
        {
            var admin = await userManager
                .FindByEmailAsync(adminEmail);

            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = adminName,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(
                    admin,
                    adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(
                        admin,
                        "Admin");

                    context.CustomerProfiles.Add(
                        new CustomerProfile
                        {
                            UserId = admin.Id,
                            StylePreference = "Elegant",
                            WantsSaleAlerts = true,
                            WantsNewArrivalAlerts = true
                        });

                    await context.SaveChangesAsync();
                }
            }
            else if (!await userManager
                         .IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        var categories = await SeedCategoriesAsync(context);
        var products = await SeedProductsAsync(context, categories);

        await SeedVariantsAsync(context, products);
        await SeedOutfitBundlesAsync(context, products);
    }

    private static async Task<Dictionary<string, Category>>
        SeedCategoriesAsync(ApplicationDbContext context)
    {
        var categoryData = new[]
        {
            new Category
            {
                Name = "Women Clothing",
                Slug = "women-clothing",
                Description = "Dresses, kurtis, tops, and elegant women's outfits.",
                ImageUrl = "https://images.unsplash.com/photo-1595777457583-95e059d581b8?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-person-dress",
                ThemeColor = "#7f1d1d",
                Audience = FashionAudience.Women,
                DisplayOrder = 1
            },
            new Category
            {
                Name = "Men Clothing",
                Slug = "men-clothing",
                Description = "Shirts, trousers, jackets, and smart men's fashion.",
                ImageUrl = "https://images.unsplash.com/photo-1507679799987-c73779587ccf?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-person",
                ThemeColor = "#1f2937",
                Audience = FashionAudience.Men,
                DisplayOrder = 2
            },
            new Category
            {
                Name = "Shoes",
                Slug = "shoes",
                Description = "Heels, sneakers, formal shoes, and everyday footwear.",
                ImageUrl = "https://images.unsplash.com/photo-1543163521-1bf539c55dd2?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-bag-heart",
                ThemeColor = "#92400e",
                Audience = FashionAudience.Unisex,
                DisplayOrder = 3
            },
            new Category
            {
                Name = "Bags",
                Slug = "bags",
                Description = "Handbags, shoulder bags, backpacks, and clutches.",
                ImageUrl = "https://images.unsplash.com/photo-1584917865442-de89df76afd3?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-handbag",
                ThemeColor = "#831843",
                Audience = FashionAudience.Women,
                DisplayOrder = 4
            },
            new Category
            {
                Name = "Watches",
                Slug = "watches",
                Description = "Classic, modern, and occasion watches.",
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-watch",
                ThemeColor = "#713f12",
                Audience = FashionAudience.Unisex,
                DisplayOrder = 5
            },
            new Category
            {
                Name = "Sunglasses",
                Slug = "sunglasses",
                Description = "Stylish sunglasses for sunny days and travel.",
                ImageUrl = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-sunglasses",
                ThemeColor = "#164e63",
                Audience = FashionAudience.Unisex,
                DisplayOrder = 6
            },
            new Category
            {
                Name = "Jewelry",
                Slug = "jewelry",
                Description = "Rings, earrings, necklaces, and occasion jewelry.",
                ImageUrl = "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-gem",
                ThemeColor = "#854d0e",
                Audience = FashionAudience.Women,
                DisplayOrder = 7
            },
            new Category
            {
                Name = "Accessories & Fragrance",
                Slug = "accessories-fragrance",
                Description = "Belts, scarves, perfumes, and finishing touches.",
                ImageUrl = "https://images.unsplash.com/photo-1541643600914-78b084683601?auto=format&fit=crop&w=900&q=80",
                IconClass = "bi-stars",
                ThemeColor = "#581c87",
                Audience = FashionAudience.Unisex,
                DisplayOrder = 8
            }
        };

        foreach (var category in categoryData)
        {
            var existing = await context.Categories
                .FirstOrDefaultAsync(item =>
                    item.Slug == category.Slug);

            if (existing is null)
            {
                context.Categories.Add(category);
            }
            else
            {
                existing.Name = category.Name;
                existing.Description = category.Description;
                existing.ImageUrl = category.ImageUrl;
                existing.IconClass = category.IconClass;
                existing.ThemeColor = category.ThemeColor;
                existing.Audience = category.Audience;
                existing.DisplayOrder = category.DisplayOrder;
                existing.IsActive = true;
            }
        }

        await context.SaveChangesAsync();

        return await context.Categories
            .ToDictionaryAsync(category => category.Slug);
    }

    private static async Task<Dictionary<string, Product>>
        SeedProductsAsync(
            ApplicationDbContext context,
            Dictionary<string, Category> categories)
    {
        var now = DateTime.UtcNow;

        var productData = new[]
        {
            Product("ASH-WOM-001", "Scarlet Evening Dress", "women-clothing", "Ayora Atelier", 8999, 6999, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Party, FashionProductType.Clothing, FitType.Slim, "Chiffon", "https://images.unsplash.com/photo-1595777457583-95e059d581b8?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-WOM-002", "Ivory Festive Kurti", "women-clothing", "Ayora Atelier", 5499, 4299, FashionAudience.Women, FashionSeason.Spring, FashionOccasion.Festive, FashionProductType.Clothing, FitType.Regular, "Cotton Silk", "https://images.unsplash.com/photo-1594633312681-425c7b97ccd1?auto=format&fit=crop&w=900&q=80", true, true, false, now),
            Product("ASH-WOM-003", "Rose Summer Dress", "women-clothing", "Ayora Atelier", 6499, null, FashionAudience.Women, FashionSeason.Summer, FashionOccasion.Casual, FashionProductType.Clothing, FitType.Relaxed, "Viscose", "https://images.unsplash.com/photo-1572804013309-59a88b7e92f1?auto=format&fit=crop&w=900&q=80", true, false, true, now),
            Product("ASH-WOM-004", "Elegant Office Blouse", "women-clothing", "Ayora Atelier", 3999, 3199, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Office, FashionProductType.Clothing, FitType.Regular, "Crepe", "https://images.unsplash.com/photo-1524504388940-b1c1722653e1?auto=format&fit=crop&w=900&q=80", false, true, false, now),
            Product("ASH-MEN-001", "Charcoal Formal Blazer", "men-clothing", "Ayora Men", 11999, 9499, FashionAudience.Men, FashionSeason.Winter, FashionOccasion.Formal, FashionProductType.Clothing, FitType.Slim, "Wool Blend", "https://images.unsplash.com/photo-1507679799987-c73779587ccf?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-MEN-002", "Classic White Oxford Shirt", "men-clothing", "Ayora Men", 4499, 3599, FashionAudience.Men, FashionSeason.AllSeason, FashionOccasion.Office, FashionProductType.Clothing, FitType.Regular, "Cotton", "https://images.unsplash.com/photo-1603252109303-2751441dd157?auto=format&fit=crop&w=900&q=80", true, true, false, now),
            Product("ASH-MEN-003", "Premium Graphic T-Shirt", "men-clothing", "Ayora Men", 2499, null, FashionAudience.Men, FashionSeason.Summer, FashionOccasion.Casual, FashionProductType.Clothing, FitType.Relaxed, "Combed Cotton", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=80", true, false, true, now),
            Product("ASH-MEN-004", "Slim Fit Indigo Jeans", "men-clothing", "Ayora Men", 5999, 4799, FashionAudience.Men, FashionSeason.AllSeason, FashionOccasion.Everyday, FashionProductType.Clothing, FitType.Skinny, "Stretch Denim", "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=900&q=80", false, true, true, now),
            Product("ASH-SHO-001", "Golden Strap Heels", "shoes", "Ayora Steps", 6999, 5499, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Party, FashionProductType.Shoes, FitType.NotApplicable, "Synthetic Leather", "https://images.unsplash.com/photo-1543163521-1bf539c55dd2?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-SHO-002", "Urban Comfort Sneakers", "shoes", "Ayora Steps", 7999, 6499, FashionAudience.Unisex, FashionSeason.AllSeason, FashionOccasion.Sports, FashionProductType.Shoes, FitType.NotApplicable, "Mesh and Rubber", "https://images.unsplash.com/photo-1560769629-975ec94e6a86?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-SHO-003", "Classic Leather Formal Shoes", "shoes", "Ayora Steps", 9499, null, FashionAudience.Men, FashionSeason.AllSeason, FashionOccasion.Formal, FashionProductType.Shoes, FitType.NotApplicable, "Leather", "https://images.unsplash.com/photo-1533867617858-e7b97e060509?auto=format&fit=crop&w=900&q=80", false, false, true, now),
            Product("ASH-BAG-001", "Burgundy Luxury Handbag", "bags", "Ayora Carry", 8999, 7199, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Party, FashionProductType.Bag, FitType.NotApplicable, "Premium Synthetic Leather", "https://images.unsplash.com/photo-1584917865442-de89df76afd3?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-BAG-002", "Tan Everyday Shoulder Bag", "bags", "Ayora Carry", 6499, 5199, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Everyday, FashionProductType.Bag, FitType.NotApplicable, "Vegan Leather", "https://images.unsplash.com/photo-1548036328-c9fa89d128fa?auto=format&fit=crop&w=900&q=80", true, true, false, now),
            Product("ASH-BAG-003", "Minimal Travel Backpack", "bags", "Ayora Carry", 7499, null, FashionAudience.Unisex, FashionSeason.AllSeason, FashionOccasion.Casual, FashionProductType.Bag, FitType.NotApplicable, "Water-Resistant Canvas", "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=80", false, false, true, now),
            Product("ASH-WAT-001", "Minimal Gold Watch", "watches", "Ayora Time", 12999, 9999, FashionAudience.Unisex, FashionSeason.AllSeason, FashionOccasion.Formal, FashionProductType.Watch, FitType.NotApplicable, "Stainless Steel", "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-WAT-002", "Classic Leather Strap Watch", "watches", "Ayora Time", 10999, 8999, FashionAudience.Men, FashionSeason.AllSeason, FashionOccasion.Office, FashionProductType.Watch, FitType.NotApplicable, "Leather and Steel", "https://images.unsplash.com/photo-1524592094714-0f0654e20314?auto=format&fit=crop&w=900&q=80", false, true, false, now),
            Product("ASH-SUN-001", "Retro Round Sunglasses", "sunglasses", "Ayora Vision", 3499, 2799, FashionAudience.Unisex, FashionSeason.Summer, FashionOccasion.Casual, FashionProductType.Sunglasses, FitType.NotApplicable, "Acetate", "https://images.unsplash.com/photo-1572635196237-14b3f281503f?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-SUN-002", "Black Aviator Sunglasses", "sunglasses", "Ayora Vision", 3999, null, FashionAudience.Unisex, FashionSeason.Summer, FashionOccasion.Everyday, FashionProductType.Sunglasses, FitType.NotApplicable, "Metal Frame", "https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=80", false, false, true, now),
            Product("ASH-JEW-001", "Crystal Celebration Ring", "jewelry", "Ayora Jewels", 5999, 4799, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Wedding, FashionProductType.Jewelry, FitType.NotApplicable, "Gold-Plated Alloy", "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-JEW-002", "Pearl Elegance Earrings", "jewelry", "Ayora Jewels", 4499, 3599, FashionAudience.Women, FashionSeason.AllSeason, FashionOccasion.Party, FashionProductType.Jewelry, FitType.NotApplicable, "Pearl and Alloy", "https://images.unsplash.com/photo-1611591437281-460bfbe1220a?auto=format&fit=crop&w=900&q=80", false, true, false, now),
            Product("ASH-ACC-001", "Signature Evening Perfume", "accessories-fragrance", "Ayora Essence", 7999, 6399, FashionAudience.Unisex, FashionSeason.AllSeason, FashionOccasion.Party, FashionProductType.Fragrance, FitType.NotApplicable, "Eau de Parfum 100 ml", "https://images.unsplash.com/photo-1541643600914-78b084683601?auto=format&fit=crop&w=900&q=80", true, true, true, now),
            Product("ASH-ACC-002", "Fresh Citrus Perfume", "accessories-fragrance", "Ayora Essence", 6999, null, FashionAudience.Unisex, FashionSeason.Summer, FashionOccasion.Everyday, FashionProductType.Fragrance, FitType.NotApplicable, "Eau de Toilette 100 ml", "https://images.unsplash.com/photo-1594035910387-fea47794261f?auto=format&fit=crop&w=900&q=80", true, false, true, now),
            Product("ASH-WOM-005", "Maroon Winter Coat", "women-clothing", "Ayora Atelier", 10999, 8799, FashionAudience.Women, FashionSeason.Winter, FashionOccasion.Formal, FashionProductType.Clothing, FitType.Regular, "Wool Blend", "https://images.unsplash.com/photo-1539109136881-3be0616acf4b?auto=format&fit=crop&w=900&q=80", false, true, true, now),
            Product("ASH-MEN-005", "Black Leather Jacket", "men-clothing", "Ayora Men", 13999, 11199, FashionAudience.Men, FashionSeason.Winter, FashionOccasion.Casual, FashionProductType.Clothing, FitType.Slim, "Premium Leather Finish", "https://images.unsplash.com/photo-1551028719-00167b16eac5?auto=format&fit=crop&w=900&q=80", true, true, true, now)
        };

        foreach (var product in productData)
        {
            product.CategoryId =
                categories[product.Category.Slug].Id;

            var existing = await context.Products
                .FirstOrDefaultAsync(item =>
                    item.Sku == product.Sku);

            if (existing is null)
            {
                product.Category = null!;
                context.Products.Add(product);
            }
            else
            {
                existing.ImageUrl = product.ImageUrl;
                existing.UpdatedAt = DateTime.UtcNow;
            }
        }

        await context.SaveChangesAsync();

        return await context.Products
            .Include(product => product.Category)
            .ToDictionaryAsync(product => product.Sku);
    }

    private static Product Product(
        string sku,
        string name,
        string categorySlug,
        string brand,
        decimal price,
        decimal? discountPrice,
        FashionAudience audience,
        FashionSeason season,
        FashionOccasion occasion,
        FashionProductType productType,
        FitType fitType,
        string fabricOrMaterial,
        string imageUrl,
        bool isNewArrival,
        bool isSale,
        bool isFeatured,
        DateTime now)
    {
        return new Product
        {
            Sku = sku,
            Name = name,
            Slug = CreateSlug(name),
            Brand = brand,
            ShortDescription =
                $"{name} designed for comfort, confidence, and elegant everyday style.",
            Description =
                $"{name} is part of the AyoraStyleHub collection. It combines premium finishing, comfortable fitting, and versatile styling for {occasion.ToString().ToLowerInvariant()} occasions.",
            Price = price,
            DiscountPrice = discountPrice,
            StockQuantity = 40,
            ImageUrl = imageUrl,
            Audience = audience,
            Season = season,
            Occasion = occasion,
            ProductType = productType,
            FitType = fitType,
            FabricOrMaterial = fabricOrMaterial,
            CareInstructions =
                "Follow the care label. Store in a cool, dry place and avoid harsh chemicals.",
            SizeGuide =
                "Choose your regular size for a standard fit. Check product variants for available sizes and colors.",
            IsNewArrival = isNewArrival,
            IsSale = isSale,
            SaleEndsAt = isSale
                ? now.AddDays(14)
                : null,
            MinimumOrderQuantity = 1,
            MaximumOrderQuantity = 5,
            IsActive = true,
            IsFeatured = isFeatured,
            CreatedAt = now,
            UpdatedAt = now,
            Category = new Category
            {
                Slug = categorySlug
            }
        };
    }

    private static async Task SeedVariantsAsync(
        ApplicationDbContext context,
        Dictionary<string, Product> products)
    {
        foreach (var product in products.Values)
        {
            var hasVariants = await context.ProductVariants
                .AnyAsync(variant =>
                    variant.ProductId == product.Id);

            if (hasVariants)
            {
                continue;
            }

            var variants = product.ProductType switch
            {
                FashionProductType.Clothing =>
                    CreateVariants(
                        product,
                        ["S", "M", "L", "XL"],
                        ["Black", "White", "Maroon"],
                        8),
                FashionProductType.Shoes =>
                    CreateVariants(
                        product,
                        ["40", "41", "42", "43", "44"],
                        ["Black", "White"],
                        6),
                FashionProductType.Jewelry =>
                    CreateVariants(
                        product,
                        ["Standard"],
                        ["Gold", "Silver", "Rose Gold"],
                        12),
                _ =>
                    CreateVariants(
                        product,
                        ["Standard"],
                        ["Black", "Gold", "Maroon"],
                        12)
            };

            context.ProductVariants.AddRange(variants);
            product.StockQuantity =
                variants.Sum(variant => variant.StockQuantity);
        }

        await context.SaveChangesAsync();
    }

    private static List<ProductVariant> CreateVariants(
        Product product,
        string[] sizes,
        string[] colors,
        int stockPerVariant)
    {
        var variants = new List<ProductVariant>();

        foreach (var size in sizes)
        {
            foreach (var color in colors)
            {
                variants.Add(new ProductVariant
                {
                    Sku =
                        $"{product.Sku}-{size}-{CreateSlug(color).ToUpperInvariant()}",
                    Size = size,
                    Color = color,
                    ColorHex = color switch
                    {
                        "Black" => "#111827",
                        "White" => "#ffffff",
                        "Maroon" => "#7f1d1d",
                        "Gold" => "#d4af37",
                        "Silver" => "#c0c0c0",
                        "Rose Gold" => "#b76e79",
                        _ => "#7f1d1d"
                    },
                    StockQuantity = stockPerVariant,
                    PriceAdjustment =
                        size == "XL" ? 200 : 0,
                    ImageUrl = product.ImageUrl,
                    IsActive = true,
                    ProductId = product.Id
                });
            }
        }

        return variants;
    }

    private static async Task SeedOutfitBundlesAsync(
        ApplicationDbContext context,
        Dictionary<string, Product> products)
    {
        var bundles = new[]
        {
            new
            {
                Name = "Scarlet Evening Look",
                Slug = "scarlet-evening-look",
                Description = "An elegant evening outfit with dress, heels, handbag, and fragrance.",
                ImageUrl = "https://images.unsplash.com/photo-1490481651871-ab68de25d43d?auto=format&fit=crop&w=900&q=80",
                Audience = FashionAudience.Women,
                Occasion = FashionOccasion.Party,
                Season = FashionSeason.AllSeason,
                Skus = new[]
                {
                    "ASH-WOM-001",
                    "ASH-SHO-001",
                    "ASH-BAG-001",
                    "ASH-ACC-001"
                }
            },
            new
            {
                Name = "Smart Office Look",
                Slug = "smart-office-look",
                Description = "A polished office outfit with shirt, blazer, watch, and formal shoes.",
                ImageUrl = "https://images.unsplash.com/photo-1507679799987-c73779587ccf?auto=format&fit=crop&w=900&q=80",
                Audience = FashionAudience.Men,
                Occasion = FashionOccasion.Office,
                Season = FashionSeason.AllSeason,
                Skus = new[]
                {
                    "ASH-MEN-001",
                    "ASH-MEN-002",
                    "ASH-WAT-002",
                    "ASH-SHO-003"
                }
            },
            new
            {
                Name = "Weekend Casual Look",
                Slug = "weekend-casual-look",
                Description = "Relaxed weekend styling with T-shirt, jeans, sneakers, and sunglasses.",
                ImageUrl = "https://images.unsplash.com/photo-1483985988355-763728e1935b?auto=format&fit=crop&w=900&q=80",
                Audience = FashionAudience.Unisex,
                Occasion = FashionOccasion.Casual,
                Season = FashionSeason.Summer,
                Skus = new[]
                {
                    "ASH-MEN-003",
                    "ASH-MEN-004",
                    "ASH-SHO-002",
                    "ASH-SUN-001"
                }
            }
        };

        foreach (var bundleData in bundles)
        {
            var exists = await context.OutfitBundles
                .AnyAsync(bundle =>
                    bundle.Slug == bundleData.Slug);

            if (exists)
            {
                continue;
            }

            var bundle = new OutfitBundle
            {
                Name = bundleData.Name,
                Slug = bundleData.Slug,
                Description = bundleData.Description,
                ImageUrl = bundleData.ImageUrl,
                Audience = bundleData.Audience,
                Occasion = bundleData.Occasion,
                Season = bundleData.Season,
                IsActive = true,
                IsFeatured = true,
                Items = bundleData.Skus
                    .Select(sku => new OutfitBundleItem
                    {
                        ProductId = products[sku].Id,
                        Quantity = 1,
                        ItemNote = "Complete outfit item"
                    })
                    .ToList()
            };

            context.OutfitBundles.Add(bundle);
        }

        await context.SaveChangesAsync();
    }

    private static string CreateSlug(string value)
    {
        return string.Join(
            "-",
            value.Trim()
                .ToLowerInvariant()
                .Split(
                    [' ', '-', '_'],
                    StringSplitOptions.RemoveEmptyEntries));
    }
}