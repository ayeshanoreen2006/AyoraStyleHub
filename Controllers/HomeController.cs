using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AyoraStyleHub.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()a
        {
            return View();
        }

        public IActionResult Privacy()using System.Diagnostics;
using AyoraStyleHub.Data;
using AyoraStyleHub.Models;
using AyoraStyleHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Controllers;

    public class HomeController(
        ApplicationDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Include(product => product.Variants)
                .Where(product => product.IsActive);

            var model = new HomeViewModel
            {
                Categories = await context.Categories
                    .AsNoTracking()
                    .Where(category => category.IsActive)
                    .OrderBy(category => category.DisplayOrder)
                    .ToListAsync(),

                NewArrivals = await products
                    .Where(product => product.IsNewArrival)
                    .OrderByDescending(product => product.CreatedAt)
                    .Take(8)
                    .ToListAsync(),

                SaleProducts = await products
                    .Where(product =>
                        product.IsSale &&
                        product.DiscountPrice.HasValue)
                    .OrderByDescending(product => product.CreatedAt)
                    .Take(8)
                    .ToListAsync(),

                WomenProducts = await products
                    .Where(product =>
                        product.Audience == FashionAudience.Women)
                    .OrderByDescending(product => product.IsFeatured)
                    .ThenByDescending(product => product.CreatedAt)
                    .Take(4)
                    .ToListAsync(),

                MenProducts = await products
                    .Where(product =>
                        product.Audience == FashionAudience.Men)
                    .OrderByDescending(product => product.IsFeatured)
                    .ThenByDescending(product => product.CreatedAt)
                    .Take(4)
                    .ToListAsync(),

                OutfitBundles = await context.OutfitBundles
                    .AsNoTracking()
                    .Include(bundle => bundle.Items)
                        .ThenInclude(item => item.Product)
                    .Where(bundle =>
                        bundle.IsActive &&
                        bundle.IsFeatured)
                    .Take(3)
                    .ToListAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId =
                    Activity.Current?.Id ??
                    HttpContext.TraceIdentifier
            });
        }
    }
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
