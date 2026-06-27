using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ProductCatalogApi.Data;

#nullable disable

namespace ProductCatalogApi.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("ProductCatalogApi.Models.Product", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Description").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<decimal>("Price").HasColumnType("decimal(18,2)");
            b.Property<int>("Stock").HasColumnType("int");

            b.HasKey("Id");
            b.ToTable("Products");

            b.HasData(
                new { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 3999.99m, Stock = 10, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new { Id = 2, Name = "Mouse", Description = "Wireless ergonomic mouse", Price = 149.99m, Stock = 50, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 299.99m, Stock = 30, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });
#pragma warning restore 612, 618
    }
}
