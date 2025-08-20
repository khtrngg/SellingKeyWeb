using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SellingKeysWeb.Models;

namespace SellingKeysWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductKey> ProductKeys { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<OrderKey> OrderKeys { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OrderKey>()
                .HasOne(ok => ok.ProductKey)
                .WithMany()
                .HasForeignKey(ok => ok.ProductKeyId)
                .OnDelete(DeleteBehavior.Restrict); // Ngăn xóa cứng nếu đang dùng

            builder.Entity<OrderKey>()
                .HasOne(ok => ok.Order)
                .WithMany(o => o.OrderKeys)
                .HasForeignKey(ok => ok.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
