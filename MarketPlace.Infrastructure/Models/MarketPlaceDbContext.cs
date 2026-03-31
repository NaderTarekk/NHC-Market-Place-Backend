using MarketPlace.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Models;

public partial class MarketPlaceDbContext : IdentityDbContext<ApplicationUser>
{
    public MarketPlaceDbContext()
    {
    }

    public MarketPlaceDbContext(DbContextOptions<MarketPlaceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> TbCategories { get; set; }
    public DbSet<Product> TbProducts { get; set; }
    public DbSet<Brand> TbBrands { get; set; }
    public DbSet<Review> TbReviews { get; set; }
    public DbSet<CartItem> TbCartItems { get; set; }
    public DbSet<WishlistItem> TbWishlistItems { get; set; }
    public DbSet<Order> TbOrders { get; set; }
    public DbSet<OrderItem> TbOrderItems { get; set; }
    public DbSet<PromoCode> TbPromoCodes { get; set; }
    public DbSet<PromoCodeUsage> TbPromoCodeUsages { get; set; }
    public DbSet<Complaint> TbComplaints { get; set; }
    public DbSet<BrandBlock> TbBrandBlocks { get; set; }
    public DbSet<ChatSession> ChatSessions { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<Shipment> TbShipments { get; set; }
    public DbSet<VendorOrder> TbVendorOrders { get; set; }
    public DbSet<VendorOrderItem> TbVendorOrderItems { get; set; }
    public DbSet<Governorate> TbGovernorates { get; set; }
    public DbSet<DeliveryFailure> TbDeliveryFailures { get; set; }
    public DbSet<UserAddress> TbUserAddresses { get; set; }
    public DbSet<Settlement> TbSettlements { get; set; }
    public DbSet<Shelf> TbShelves { get; set; }
    public DbSet<NewsletterSubscription> TbNewsletterSubscriptions { get; set; }
    public DbSet<Testimonial> TbTestimonials { get; set; }
    public DbSet<SectionProduct> TbSectionProducts { get; set; }
    public DbSet<Banner> TbBanners { get; set; }
    public DbSet<WarehouseOrder> TbWarehouseOrders { get; set; }
    public DbSet<FeaturedSection> TbFeaturedSections { get; set; }

    public DbSet<ProductVariant> TbProductVariants { get; set; }

    public DbSet<ReturnRequest> TbReturnRequests { get; set; }
    public DbSet<ReturnItem> TbReturnItems { get; set; }
    public DbSet<CustomerWallet> TbCustomerWallets { get; set; }
    public DbSet<WalletTransaction> TbWalletTransactions { get; set; }
    //public DbSet<CustomerServiceAgent> CustomerServiceAgents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        OnModelCreatingPartial(modelBuilder);

        // OrderItem - Disable cascade delete
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(oi => oi.Vendor)
                .WithMany()
                .HasForeignKey(oi => oi.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Total).HasPrecision(18, 2);
        });

        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => e.OrderNumber).IsUnique();

            entity.HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.DeliveryAgent)
                .WithMany()
                .HasForeignKey(o => o.DeliveryAgentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.SubTotal).HasPrecision(18, 2);
            entity.Property(e => e.ShippingCost).HasPrecision(18, 2);
            entity.Property(e => e.Discount).HasPrecision(18, 2);
            entity.Property(e => e.Tax).HasPrecision(18, 2);
            entity.Property(e => e.Total).HasPrecision(18, 2);

            entity.HasOne(e => e.Governorate)
       .WithMany()
       .HasForeignKey(e => e.GovernorateId)
       .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.PromoCode)
                .WithMany()
                .HasForeignKey(e => e.PromoCodeId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.Property(e => e.CustomerQRCode).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.CustomerQRCode);
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(e => e.SKU).IsUnique();
            entity.HasIndex(e => e.Slug).IsUnique();

            entity.HasOne(p => p.Vendor)
                .WithMany()
                .HasForeignKey(p => p.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.OriginalPrice).HasPrecision(18, 2);
            entity.Property(e => e.CostPrice).HasPrecision(18, 2);
            entity.Property(e => e.Rating).HasPrecision(3, 2);
        });

        // Review
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasIndex(r => new { r.UserId, r.ProductId }).IsUnique();

            entity.HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // CartItem
        modelBuilder.Entity<CartItem>(entity =>
        {
            // ✅ حدد الطول
            entity.Property(e => e.SelectedSize).HasMaxLength(50);
            entity.Property(e => e.SelectedColor).HasMaxLength(50);
            entity.Property(e => e.PriceAdjustment).HasPrecision(18, 2);

            // ✅ Unique index جديد
            entity.HasIndex(c => new { c.UserId, c.ProductId, c.SelectedSize, c.SelectedColor }).IsUnique();

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Product)
                .WithMany()
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // WishlistItem
        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();

            entity.HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(w => w.Product)
                .WithMany(p => p.WishlistItems)
                .HasForeignKey(w => w.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // category
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);

            // Self-referencing relationship
            entity.HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict); // منع حذف صنف له أصناف فرعية
        });

        modelBuilder.Entity<ChatSession>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.SessionCode).IsUnique();

            entity.HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Agent)
                .WithMany()
                .HasForeignKey(s => s.AgentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ChatMessage
        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => m.SessionId);

            entity.HasOne(m => m.Session)
                .WithMany(s => s.Messages)
                .HasForeignKey(m => m.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.ShipmentBarcode).IsUnique();

            entity.HasOne(s => s.Order)
                .WithOne()
                .HasForeignKey<Shipment>(s => s.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.IsCashCollected)
                .HasDefaultValue(false);

            entity.Property(e => e.IsSettled)
                .HasDefaultValue(false);
        });

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.CommissionRate)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(10.0m);
        });

        // VendorOrder
        modelBuilder.Entity<VendorOrder>(entity =>
        {
            entity.HasKey(vo => vo.Id);
            entity.HasIndex(vo => vo.VendorOrderBarcode).IsUnique();

            entity.HasOne(vo => vo.Shipment)
                .WithMany(s => s.VendorOrders)
                .HasForeignKey(vo => vo.ShipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(vo => vo.Vendor)
                .WithMany()
                .HasForeignKey(vo => vo.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(vo => vo.DeliveryAgent)
                .WithMany()
                .HasForeignKey(vo => vo.DeliveryAgentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.IsCashCollected)
                 .HasDefaultValue(false);

            entity.Property(e => e.IsSettled)
                .HasDefaultValue(false);
        });

        // VendorOrderItem
        modelBuilder.Entity<VendorOrderItem>(entity =>
        {
            entity.HasKey(voi => voi.Id);
            entity.HasIndex(voi => voi.ItemBarcode).IsUnique();

            entity.HasOne(voi => voi.VendorOrder)
                .WithMany(vo => vo.Items)
                .HasForeignKey(voi => voi.VendorOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(voi => voi.OrderItem)
                .WithMany()
                .HasForeignKey(voi => voi.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Total).HasPrecision(18, 2);
        });


        // Governorate
        modelBuilder.Entity<Governorate>(entity =>
        {
            entity.ToTable("TbGovernorates");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.NameAr).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NameEn).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ShippingCost).HasColumnType("decimal(18,2)");
        });

        // DeliveryFailure
        modelBuilder.Entity<DeliveryFailure>(entity =>
        {
            entity.ToTable("TbDeliveryFailures");
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Order)
                .WithMany(o => o.DeliveryFailures)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ReportedBy)
                .WithMany()
                .HasForeignKey(e => e.ReportedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserAddress>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.Label).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.AddressLine).IsRequired().HasMaxLength(500);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // ✅ Settlement Configuration
        modelBuilder.Entity<Settlement>(entity =>
        {
            entity.ToTable("TbSettlements");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(e => e.SettlementDate)
                .IsRequired();

            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.User)
                .WithMany(u => u.Settlements)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Shelf>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.QRCode).HasMaxLength(200);
        });

        // WarehouseOrder Configuration
        modelBuilder.Entity<WarehouseOrder>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Order)
                .WithOne(o => o.WarehouseOrder)
                .HasForeignKey<WarehouseOrder>(e => e.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Shelf)
                .WithMany(s => s.WarehouseOrders)
                .HasForeignKey(e => e.ShelfId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.StoredBy)
                .WithMany()
                .HasForeignKey(e => e.StoredById)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ReturnRequest>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.ReturnBarcode).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.CreatedAt);

            entity.Property(e => e.ReturnBarcode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ReasonDetails).HasMaxLength(1000);
            entity.Property(e => e.VendorNotes).HasMaxLength(1000);
            entity.Property(e => e.AdminNotes).HasMaxLength(1000);
            entity.Property(e => e.InspectionNotes).HasMaxLength(1000);

            entity.Property(e => e.RefundAmount).HasPrecision(18, 2);
            entity.Property(e => e.ShippingDeduction).HasPrecision(18, 2);
            entity.Property(e => e.TotalRefund).HasPrecision(18, 2);

            // Relations - كلها Restrict عشان نتجنب Cascade cycles
            entity.HasOne(e => e.Order)
                .WithMany()
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Vendor)
                .WithMany()
                .HasForeignKey(e => e.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Admin)
                .WithMany()
                .HasForeignKey(e => e.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DeliveryAgent)
                .WithMany()
                .HasForeignKey(e => e.DeliveryAgentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.InspectedBy)
                .WithMany()
                .HasForeignKey(e => e.InspectedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ReturnItem Configuration
        modelBuilder.Entity<ReturnItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.ReturnRequestId);
            entity.HasIndex(e => e.OrderItemId);
            entity.HasIndex(e => e.VendorId);

            entity.Property(e => e.ProductNameAr).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ProductNameEn).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ProductImage).HasMaxLength(500);
            entity.Property(e => e.VariantInfo).HasMaxLength(200);
            entity.Property(e => e.ItemInspectionNotes).HasMaxLength(500);

            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Total).HasPrecision(18, 2);

            // Relations - كلها Restrict عشان نتجنب Cascade cycles
            entity.HasOne(e => e.ReturnRequest)
                .WithMany(r => r.Items)
                .HasForeignKey(e => e.ReturnRequestId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade هنا بس لأن مفيش cycle

            entity.HasOne(e => e.OrderItem)
                .WithMany()
                .HasForeignKey(e => e.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict); // ⚠️ Restrict مش Cascade

            entity.HasOne(e => e.Vendor)
                .WithMany()
                .HasForeignKey(e => e.VendorId)
                .OnDelete(DeleteBehavior.Restrict); // ⚠️ Restrict مش Cascade
        });

        // CustomerWallet Configuration
        modelBuilder.Entity<CustomerWallet>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CustomerId).IsUnique();
            entity.Property(e => e.Balance).HasPrecision(18, 2);

            entity.HasOne(e => e.Customer)
                .WithOne()
                .HasForeignKey<CustomerWallet>(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // ⚠️ Restrict مش Cascade
        });

        // WalletTransaction Configuration
        modelBuilder.Entity<WalletTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.WalletId);
            entity.HasIndex(e => e.CreatedAt);

            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.BalanceBefore).HasPrecision(18, 2);
            entity.Property(e => e.BalanceAfter).HasPrecision(18, 2);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ReferenceType).HasMaxLength(50);

            entity.HasOne(e => e.Wallet)
                .WithMany(w => w.Transactions)
                .HasForeignKey(e => e.WalletId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
