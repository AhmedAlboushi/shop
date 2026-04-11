using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;


namespace Shop.Infrastructure.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options)
        {
        }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<UserCredential> UserCredentials { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Basket> Baskets { get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.UserName)
                .IsUnique();
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()");

                entity.Property(u => u.UserName).HasMaxLength(20);
                entity.Property(u => u.Email).HasMaxLength(255);
                entity.Property(u => u.PasswordHash).HasMaxLength(255);

            });
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasData(
                                  new Role { RoleId = 1, RoleName = "Admin" },
                                  new Role { RoleId = 2, RoleName = "Customer" }
                              );

            });

            modelBuilder.Entity<Basket>(entity =>
            {
                entity.HasIndex(b => b.UserId)
                .IsUnique();
            });


            modelBuilder.Entity<UserCredential>(entity =>
            {
                entity.HasIndex(u => u.UserId)
                .IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.ProductName);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.CategoryName)
                .IsUnique();
            });

            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.HasIndex(c => c.ProductId);

                entity.HasIndex(c => c.CategoryId);

                entity.HasIndex(c => new { c.ProductId, c.CategoryId }).IsUnique();


            });

            modelBuilder.Entity<BasketItem>(entity =>
            {
                entity.HasIndex(b => b.BasketId);
            });
        }
    }
}
