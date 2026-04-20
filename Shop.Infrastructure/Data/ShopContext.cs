using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;


namespace Shop.Infrastructure.Data
{
    public class ShopContext : DbContext
    {
        public ShopContext(DbContextOptions<ShopContext> options) : base(options)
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

        public DbSet<Merchant> Merchants { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }

        public DbSet<Company> Companies { get; set; }

        public DbSet<CompanyType> CompanyTypes { get; set; }

        public DbSet<MerchantApplication> MerchantApplications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.UserName).IsUnique();
                entity.Property(u => u.UserName).HasMaxLength(20);

                entity.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Email).HasMaxLength(255);

                entity.Property(u => u.PasswordHash).HasMaxLength(255);

                entity.Property(u => u.Phone).HasMaxLength(15);

                entity.HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasData(
                    new Role { RoleId = 1, RoleName = "Admin" },
                    new Role { RoleId = 2, RoleName = "Merchant" },
                    new Role { RoleId = 3, RoleName = "Customer" }
                );

         
            });

            modelBuilder.Entity<UserCredential>(entity =>
            {
                entity.HasOne(uc => uc.User)
                      .WithOne(u => u.UserCredential)
                      .HasForeignKey<UserCredential>(uc => uc.UserId);
            });

            modelBuilder.Entity<Basket>(entity =>
            {
                entity.HasOne(b => b.User)
                      .WithOne(u => u.Basket)
                      .HasForeignKey<Basket>(b => b.UserId);
            });

            modelBuilder.Entity<BasketItem>(entity =>
            {
                entity.HasOne(bi => bi.Basket)
                      .WithMany(b => b.BasketItems)
                      .HasForeignKey(bi => bi.BasketId);

                entity.HasOne(bi => bi.Product)
                      .WithMany()
                      .HasForeignKey(bi => bi.ProductId);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.ProductName);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.CategoryName).IsUnique();
                entity.Property(c => c.CategoryName).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.HasIndex(pc => new { pc.ProductId, pc.CategoryId })
                 .IsUnique();

                entity.HasOne(pc => pc.Product)
                      .WithMany(p => p.ProductCategories)
                      .HasForeignKey(pc => pc.ProductId);

                entity.HasOne(pc => pc.Category)
                      .WithMany(c => c.ProductCategories)
                      .HasForeignKey(pc => pc.CategoryId);
            });

            modelBuilder.Entity<Merchant>(entity =>
            {           
                entity.HasOne(m => m.User)
                      .WithOne()
                      .HasForeignKey<Merchant>(m => m.UserId);
            });

            modelBuilder.Entity<UserAddress>(entity =>
            {
                entity.Property(x => x.City).HasMaxLength(50);
                entity.Property(x => x.District).HasMaxLength(50);
                entity.Property(x => x.Street).HasMaxLength(100);
                entity.Property(x => x.BuildingNo).HasMaxLength(15);
                entity.Property(x => x.ApartmentNo).HasMaxLength(15);
                entity.Property(x => x.Notes).HasMaxLength(250);

                entity.HasOne(ua => ua.User)
                      .WithMany(u => u.UserAddresses)
                      .HasForeignKey(ua => ua.UserId);
            });

            modelBuilder.Entity<Company>(entity =>
            {
                entity.Property(c => c.CompanyName)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(c => c.Description)
                      .HasMaxLength(500);

                entity.HasIndex(c => c.CompanyName)
                      .IsUnique();

                entity.HasOne(c => c.Merchant)
                      .WithOne(m => m.Company)
                      .HasForeignKey<Company>(c => c.MerchantId);

                entity.HasMany(c => c.Products)
                      .WithOne(p => p.Company)
                      .HasForeignKey(p => p.CompanyId);

                entity.HasOne(c => c.CompanyType)
                      .WithMany(ct => ct.Companies)
                      .HasForeignKey(c => c.CompanyTypeId);
            });

            modelBuilder.Entity<CompanyType>(entity =>
            {
                entity.Property(ct => ct.CompanyTypeName)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasData(
                     new CompanyType { CompanyTypeId = 1, CompanyTypeName = "Restaurant" },
                     new CompanyType { CompanyTypeId = 2, CompanyTypeName = "Fast Food" },
                     new CompanyType { CompanyTypeId = 3, CompanyTypeName = "Café" },
                     new CompanyType { CompanyTypeId = 4, CompanyTypeName = "Bakery" },
                     new CompanyType { CompanyTypeId = 5, CompanyTypeName = "Dessert / Sweets" },
                     new CompanyType { CompanyTypeId = 6, CompanyTypeName = "Catering" },
                     new CompanyType { CompanyTypeId = 7, CompanyTypeName = "Grocery / Supermarket" },
                     new CompanyType { CompanyTypeId = 8, CompanyTypeName = "Food Delivery" },
                     new CompanyType { CompanyTypeId = 9, CompanyTypeName = "Water / Beverages" }
                     );
            });

            modelBuilder.Entity<MerchantApplication>(entity =>
            {
                entity.Property(ma=>ma.CompanyName)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(ma => ma.Description)
                      .HasMaxLength(500)
                      .IsRequired();

                entity.HasOne(ma=>ma.CompanyType)
                      .WithMany(ct=>ct.MerchantApplications)
                      .HasForeignKey(ma=>ma.CompanyTypeId);
                
            });
        }
    }
}
