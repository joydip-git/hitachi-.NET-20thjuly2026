using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PmsApp.Repository.Entities;

namespace PmsApp.Repository.Context
{
    public class HitachiDbContext : DbContext
    {
        public HitachiDbContext(DbContextOptions<HitachiDbContext> options)
            : base(options)
        {

        }
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<ProductEntity> Products { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    //optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);            
             // optionsBuilder.UseSqlServer("server=.\\sqlexpress;database=hitachidb;Integrated Security=True;Trust Server Certificate=True");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            EntityTypeBuilder<CategoryEntity> categoryBuilder = modelBuilder.Entity<CategoryEntity>();

            categoryBuilder
                .ToTable("categories")
                .HasKey(c => c.CategoryId);

            categoryBuilder
                .Property<int>(c => c.CategoryId)
                .HasColumnName("categoryid")
                .UseIdentityColumn(100, 1)
                .HasColumnType("int");

            categoryBuilder
                .Property<string>(c => c.CategoryName)
                .HasColumnName("categoryname")
                .HasColumnType("varchar(50)")
                .IsRequired();

            var productBuilder = modelBuilder.Entity<ProductEntity>();
            productBuilder
                .ToTable("products")
                .HasKey(p => p.ProductId);

            productBuilder
                .Property<int>(p => p.ProductId)
                .HasColumnName("productid")
                .UseIdentityColumn(100, 1)
                .HasColumnType("int");

            productBuilder
                .Property<string>(p => p.ProductName)
                .HasColumnName("productname")
                .HasColumnType("varchar(50)")
                .IsRequired();

            productBuilder
                .Property<string?>(p => p.Description)
                .HasColumnName("description")
                .HasColumnType("varchar(max)")
                .IsRequired(false);

            productBuilder
                .Property<string>(p => p.ProductCode)
                .HasColumnName("productcode")
                .HasColumnType("varchar(10)")
                .IsRequired();

            productBuilder
                .Property<DateOnly>(p => p.ReleaseDate)
                .HasColumnName("releasedate")
                .HasColumnType("date")
                .IsRequired();

            productBuilder
                .Property<decimal>(p => p.Price)
                .HasColumnName("price")
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            productBuilder
                .Property<decimal>(p => p.StarRating)
                .HasColumnName("starrating")
                .HasColumnType("decimal(2,1)")
                .HasDefaultValue(0);

            productBuilder
                .Property<string?>(p => p.ImageUrl)
                .HasColumnName("imageurl")
                .HasColumnType("varchar(max)")
                .IsRequired(false);

            productBuilder
                 .Property<int?>(p => p.CategoryId)
                 .HasColumnName("categoryid")
                 .HasColumnType("int")
                 .IsRequired(false);

            productBuilder
                .HasOne<CategoryEntity>(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);
        }
    }
}
