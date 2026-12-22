using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexTechStore.Models;

namespace NexTechStore.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Combo> Combos => Set<Combo>();
    public DbSet<ComboItem> ComboItems => Set<ComboItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderDetailComponent> OrderDetailComponents => Set<OrderDetailComponent>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();
    public DbSet<VisitLog> VisitLogs => Set<VisitLog>();
    public DbSet<EmailLog> EmailLogs => Set<EmailLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Category>().HasIndex(c => c.Slug).IsUnique();
        builder.Entity<Brand>().HasIndex(b => b.Slug).IsUnique();
        builder.Entity<Product>().HasIndex(p => p.Slug).IsUnique();
        builder.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        builder.Entity<Article>().HasIndex(a => a.Slug).IsUnique();
        builder.Entity<Voucher>().HasIndex(v => v.Code).IsUnique();
        builder.Entity<Combo>().HasIndex(c => c.Slug).IsUnique();
        builder.Entity<Order>().HasIndex(o => o.PaymentTxnRef);
        builder.Entity<Order>().HasIndex(o => o.Code).IsUnique();
        builder.Entity<NewsletterSubscriber>().HasIndex(n => n.Email).IsUnique();
        builder.Entity<Category>()
            .HasOne(c => c.Parent).WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Product>()
            .HasOne(p => p.GiftProduct).WithMany()
            .HasForeignKey(p => p.GiftProductId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrderDetail>()
            .HasOne(d => d.Product).WithMany().HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrderDetail>()
            .HasOne(d => d.Combo).WithMany().HasForeignKey(d => d.ComboId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrderDetailComponent>()
            .HasOne(c => c.Product).WithMany().HasForeignKey(c => c.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        foreach (var entity in builder.Model.GetEntityTypes())
            foreach (var prop in entity.GetProperties().Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
                prop.SetColumnType("decimal(18,2)");
    }
}
