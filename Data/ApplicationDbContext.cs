using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RJCode.Infrastructure.Data
{
    using Microsoft.EntityFrameworkCore;
    using RJCode.Domain.Entities;

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FullName).HasMaxLength(200);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Role configuration
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.RoleName).IsUnique();
            });

            // Permission configuration
            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PermissionName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Module).HasMaxLength(50);
            });

            // UserRole configuration
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(e => e.UserId);
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(e => e.RoleId);
            });

            // RolePermission configuration
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.RolePermissions)
                    .HasForeignKey(e => e.RoleId);
                entity.HasOne(e => e.Permission)
                    .WithMany(p => p.RolePermissions)
                    .HasForeignKey(e => e.PermissionId);
            });

            // Product configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Supplier)
                    .WithMany(s => s.Products)
                    .HasForeignKey(e => e.SupplierId);
            });

            // Supplier configuration
            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, RoleName = "Super Admin", Description = "Full system access", IsActive = true, CreatedAt = DateTime.Now },
                new Role { Id = 2, RoleName = "User Admin", Description = "User management", IsActive = true, CreatedAt = DateTime.Now },
                new Role { Id = 3, RoleName = "Billing Admin", Description = "Billing operations", IsActive = true, CreatedAt = DateTime.Now },
                new Role { Id = 4, RoleName = "Manager", Description = "Management access", IsActive = true, CreatedAt = DateTime.Now },
                new Role { Id = 5, RoleName = "Standard", Description = "Standard user access", IsActive = true, CreatedAt = DateTime.Now }
            );

            // Seed Permissions
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, PermissionName = "User.Create", Module = "User", Description = "Create users", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 2, PermissionName = "User.Read", Module = "User", Description = "View users", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 3, PermissionName = "User.Update", Module = "User", Description = "Update users", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 4, PermissionName = "User.Delete", Module = "User", Description = "Delete users", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 5, PermissionName = "Product.Create", Module = "Product", Description = "Create products", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 6, PermissionName = "Product.Read", Module = "Product", Description = "View products", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 7, PermissionName = "Product.Update", Module = "Product", Description = "Update products", IsActive = true, CreatedAt = DateTime.Now },
                new Permission { Id = 8, PermissionName = "Product.Delete", Module = "Product", Description = "Delete products", IsActive = true, CreatedAt = DateTime.Now }
            );

            // Seed default admin user (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@rjcodeadvance.com",
                    PasswordHash = "$2a$11$xyz...", // BCrypt hash placeholder
                    FullName = "System Administrator",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            // Assign Super Admin role to default user
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { Id = 1, UserId = 1, RoleId = 1, IsActive = true, CreatedAt = DateTime.Now }
            );
        }
    }
}
