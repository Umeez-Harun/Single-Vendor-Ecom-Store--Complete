using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext() { }
        public ApplicationDbContext(DbContextOptions options): base(options) { }

        public DbSet<Address> Address { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<CartItem> CartItem { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Coupon> Coupon { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderItem> OrderItem { get; set; }
        public DbSet<Payment> Payment { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductImage> ProductImage { get; set; }
        public DbSet<ProductVariant> ProductVariant { get; set; }
        public DbSet<Review> Review { get; set; }
        public DbSet<Shipment> Shipment { get; set; }
        public DbSet<StoreSettings> StoreSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Address>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.userID);
                entity.Property(e => e.isDeleted).HasDefaultValue(false);
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.country);
                entity.HasIndex(e => e.city);
            });

            builder.Entity<Cart>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.userID);
            });
            builder.Entity<CartItem>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.cartID);
                entity.HasIndex(e => e.productVariantID);
            });
            builder.Entity<Category>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.name).IsUnique().HasFilter("[isDeleted] = 0");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.isDeleted).HasDefaultValue(false);
            });
            builder.Entity<Coupon>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.code).IsUnique();
                entity.HasIndex(e => e.expiry);
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.isDeleted).HasDefaultValue(false);
                entity.Property(e => e.isActive).HasDefaultValue(true);
            });
            builder.Entity<Order>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.userID);
                entity.HasIndex(e => e.status);
                entity.HasIndex(e => e.guestID);
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
            });
            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.orderID);
                entity.HasIndex(e => e.productVariantID);
            });
            builder.Entity<Payment>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.orderID);
                entity.HasIndex(e => e.status);
                entity.HasIndex(e => e.transaction).IsUnique();
                entity.Property(e => e.isRefundRequested).HasDefaultValue(false);
                entity.Property(e => e.isRefundAuthorized).HasDefaultValue(false);
            });
            builder.Entity<Product>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.categoryID);
                entity.HasIndex(e => e.name);
                entity.Property(e => e.isDeleted).HasDefaultValue(false);
            });
            builder.Entity<ProductImage>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.HasIndex(e => e.productID);
                entity.HasIndex(e => e.publicID).IsUnique();
                entity.Property(e => e.isPrimary).HasDefaultValue(false);
            });
            builder.Entity<ProductVariant>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.productID);
                entity.HasIndex(e => new { e.productID, e.size, e.color}).IsUnique();
            });
            builder.Entity<Review>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.userID);
                entity.HasIndex(e => e.productID);
                entity.Property(e => e.isDeleted).HasDefaultValue(false);
            });
            builder.Entity<Shipment>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.createdAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasIndex(e => e.orderID);
                entity.HasIndex(e => e.addressID);
                entity.HasIndex(e => e.status);
                entity.HasIndex(e => e.trackingNo).IsUnique();
            });
            builder.Entity<StoreSettings>(entity =>
            {
                entity.Property(e => e.id).HasDefaultValueSql("NEWSEQUENTIALID()");
                entity.Property(e => e.updatedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasData(new StoreSettings
                {
                    id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    storeName = "Anzar's",
                    email = "anzars@gmail.com",
                    phoneNo = "+254715496790",
                    country = "Kenya",
                    city = "Mombasa",
                    shippingWithinCity = 250,
                    shippingWithinCountry = 450,
                    shippingOutsideCountry = 700,
                    updatedAt = new DateTime(2026, 11, 15, 0, 0, 0, DateTimeKind.Utc)
                });
            });
        }
    }
}
