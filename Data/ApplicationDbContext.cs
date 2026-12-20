using AyoraStyleHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AyoraStyleHub.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductVariant> ProductVariants =>
        Set<ProductVariant>();

    public DbSet<CustomerProfile> CustomerProfiles =>
        Set<CustomerProfile>();

    public DbSet<Address> Addresses => Set<Address>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<WishlistItem> WishlistItems =>
        Set<WishlistItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<Review> Reviews => Set<Review>();

    public DbSet<OutfitBundle> OutfitBundles =>
        Set<OutfitBundle>();

    public DbSet<OutfitBundleItem> OutfitBundleItems =>
        Set<OutfitBundleItem>();

    public DbSet<Notification> Notifications =>
        Set<Notification>();

    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(user => user.CustomerProfile)
                .WithOne(profile => profile.User)
                .HasForeignKey<CustomerProfile>(
                    profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(user => user.Addresses)
                .WithOne(address => address.User)
                .HasForeignKey(address => address.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(category => category.Slug)
                .IsUnique();

            entity.HasMany(category => category.Products)
                .WithOne(product => product.Category)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Product>(entity =>
        {
            entity.HasIndex(product => product.Sku)
                .IsUnique();

            entity.HasIndex(product => product.Slug)
                .IsUnique();

            entity.HasIndex(product => product.Audience);

            entity.HasIndex(product => product.Season);

            entity.HasIndex(product => product.Occasion);

            entity.HasIndex(product => product.IsSale);

            entity.HasIndex(product => product.IsNewArrival);

            entity.HasMany(product => product.Variants)
                .WithOne(variant => variant.Product)
                .HasForeignKey(variant => variant.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ProductVariant>(entity =>
        {
            entity.HasIndex(variant => variant.Sku)
                .IsUnique();

            entity.HasIndex(variant => new
            {
                variant.ProductId,
                variant.Size,
                variant.Color
            });
        });

        builder.Entity<CustomerProfile>(entity =>
        {
            entity.HasIndex(profile => profile.UserId)
                .IsUnique();
        });

        builder.Entity<Cart>(entity =>
        {
            entity.HasIndex(cart => cart.UserId)
                .IsUnique();

            entity.HasOne(cart => cart.User)
                .WithMany()
                .HasForeignKey(cart => cart.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(cart => cart.Items)
                .WithOne(item => item.Cart)
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CartItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.CartId,
                item.ProductId,
                item.ProductVariantId
            });

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(item => item.ProductVariant)
                .WithMany()
                .HasForeignKey(item => item.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<WishlistItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.UserId,
                item.ProductId
            }).IsUnique();

            entity.HasOne(item => item.User)
                .WithMany()
                .HasForeignKey(item => item.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Order>(entity =>
        {
            entity.HasIndex(order => order.OrderNumber)
                .IsUnique();

            entity.HasIndex(order => order.PlacedAt);

            entity.HasOne(order => order.User)
                .WithMany()
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(order => order.Address)
                .WithMany()
                .HasForeignKey(order => order.AddressId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(order => order.Payment)
                .WithOne(payment => payment.Order)
                .HasForeignKey<Payment>(
                    payment => payment.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OrderItem>(entity =>
        {
            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(item => item.ProductVariant)
                .WithMany()
                .HasForeignKey(item => item.ProductVariantId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Payment>(entity =>
        {
            entity.HasIndex(payment => payment.OrderId)
                .IsUnique();
        });

        builder.Entity<Review>(entity =>
        {
            entity.HasIndex(review => new
            {
                review.UserId,
                review.ProductId
            }).IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Reviews_Rating",
                    "[Rating] >= 1 AND [Rating] <= 5");

                table.HasCheckConstraint(
                    "CK_Reviews_QualityRating",
                    "[QualityRating] >= 1 AND [QualityRating] <= 5");
            });

            entity.HasOne(review => review.Product)
                .WithMany()
                .HasForeignKey(review => review.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(review => review.User)
                .WithMany()
                .HasForeignKey(review => review.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OutfitBundle>(entity =>
        {
            entity.HasIndex(bundle => bundle.Slug)
                .IsUnique();

            entity.HasMany(bundle => bundle.Items)
                .WithOne(item => item.OutfitBundle)
                .HasForeignKey(item => item.OutfitBundleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OutfitBundleItem>(entity =>
        {
            entity.HasIndex(item => new
            {
                item.OutfitBundleId,
                item.ProductId
            }).IsUnique();

            entity.HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasIndex(notification => new
            {
                notification.UserId,
                notification.IsRead,
                notification.CreatedAt
            });

            entity.HasOne(notification => notification.User)
                .WithMany()
                .HasForeignKey(notification => notification.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}