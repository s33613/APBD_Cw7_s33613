using APBD_Cw7_s33613.Modules;
using Microsoft.EntityFrameworkCore;

namespace APBD_Cw7_s33613.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<PCs> PCs {get; set;}
    public DbSet<Components> Components {get; set;}
    public DbSet<PCComponents> PCComponents {get; set;}
    public DbSet<ComponentTypes> ComponentTypes {get; set;}
    public DbSet<ComponentManufacturers> ComponentManufacturers {get; set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ComponentManufacturers>().HasData([
            new ComponentManufacturers { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturers { Id = 2, Abbreviation = "INTEL", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) },
            new ComponentManufacturers { Id = 3, Abbreviation = "NVIDIA", FullName = "Nvidia Corporation", FoundationDate = new DateTime(1993, 4, 5) }
        ]);
        modelBuilder.Entity<ComponentTypes>().HasData([
            new ComponentTypes { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentTypes { Id = 2, Abbreviation = "GPU", Name = "Karta graficzna" },
            new ComponentTypes { Id = 3, Abbreviation = "RAM", Name = "Pamięć operacyjna" }
        ]);
        modelBuilder.Entity<Components>().HasData([
            new Components 
            { 
                Code = "COMP000001", // Maksymalnie 10 znaków ze względu na char(10)
                Name = "Ryzen 5 5600X", 
                Description = "Wydajny procesor 6-rdzeniowy", 
                ComponentManufacturesId = 1,
                ComponentTypesId = 1,
            },
            new Components 
            { 
                Code = "COMP000002", 
                Name = "Core i5-12400F", 
                Description = "Procesor Intel 12-tej generacji", 
                ComponentManufacturesId = 2,
                ComponentTypesId = 1,
            },
            new Components 
            { 
            Code = "COMP000003", 
            Name = "RTX 4060 Ti", 
            Description = "Wydajna karta graficzna", 
            ComponentManufacturesId = 3,
            ComponentTypesId = 2,
            }
        ]);
        modelBuilder.Entity<PCs>().HasData([
            new PCs { Id = 1, Name = "Gamer Pro", Weight = 12.5f, Warranty = 24, Stock = 5, CreatedAt = new DateTime(2024, 5, 1) },
            new PCs { Id = 2, Name = "Office Basic", Weight = 8.0f, Warranty = 12, Stock = 15, CreatedAt = new DateTime(1023, 5, 1) },
            new PCs { Id = 3, Name = "Render Beast", Weight = 18.2f, Warranty = 36, Stock = 2, CreatedAt = new DateTime(2025, 5, 1) }
        ]);
        modelBuilder.Entity<PCComponents>().HasData([
            new PCComponents
            {
                PCId = 1,
                ComponentCode = "COMP000001",
                Ammount = 1
            },
            new PCComponents
            {
                PCId = 1,
                ComponentCode = "COMP000003",
                Ammount = 1
            },
            new PCComponents
            {
                PCId = 2,
                ComponentCode = "COMP000002",
                Ammount = 1
            }
        ]);
    }
}