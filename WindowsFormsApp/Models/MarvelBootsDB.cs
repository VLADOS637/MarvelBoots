using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace MarvelBoots.Models
{
    public partial class MarvelBootsDB : DbContext
    {
        public MarvelBootsDB()
            : base("name=MarvelBootsDB")
        {
        }

        public virtual DbSet<Categories> Categories { get; set; }
        public virtual DbSet<OrderItems> OrderItems { get; set; }
        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<Productions> Productions { get; set; }
        public virtual DbSet<ProductNames> ProductNames { get; set; }
        public virtual DbSet<Products> Products { get; set; }
        public virtual DbSet<ProductSizes> ProductSizes { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<Subcategories> Subcategories { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categories>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Categories)
                .HasForeignKey(e => e.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Categories>()
                .HasMany(e => e.Products)
                .WithRequired(e => e.Categories)
                .HasForeignKey(e => e.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Orders>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Orders)
                .HasForeignKey(e => e.OrderId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Productions>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.Productions)
                .HasForeignKey(e => e.ProductionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Productions>()
                .HasMany(e => e.Products)
                .WithRequired(e => e.Productions)
                .HasForeignKey(e => e.ProductionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductNames>()
                .HasMany(e => e.OrderItems)
                .WithRequired(e => e.ProductNames)
                .HasForeignKey(e => e.NameProductId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductNames>()
                .HasMany(e => e.Products)
                .WithRequired(e => e.ProductNames)
                .HasForeignKey(e => e.ProductNameId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Products>()
                .HasMany(e => e.ProductSizes)
                .WithRequired(e => e.Products)
                .HasForeignKey(e => e.ProductId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ProductSizes>()
                .Property(e => e.ProductSize)
                .HasPrecision(5, 1);

            modelBuilder.Entity<Roles>()
                .HasMany(e => e.Users)
                .WithRequired(e => e.Roles)
                .HasForeignKey(e => e.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Subcategories>()
                .HasMany(e => e.Products)
                .WithRequired(e => e.Subcategories)
                .HasForeignKey(e => e.SubcategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Orders)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.UserId)
                .WillCascadeOnDelete(false);
        }
    }
}
