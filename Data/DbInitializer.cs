using System;
using System.Linq;
using Sarbottam_Cement_Managment_System.Models;

namespace Sarbottam_Cement_Managment_System.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed Departments if empty
            if (!context.Departments.Any())
            {
                var departments = new Department[]
                {
                    new Department { Name = "Production", Description = "Manages cement manufacturing, kiln operations, and raw mill processing." },
                    new Department { Name = "Quality Control", Description = "Tests and ensures cement strength, composition, and grade standards." },
                    new Department { Name = "Sales & Marketing", Description = "Handles cement distribution, corporate clients, and retail sales." },
                    new Department { Name = "Human Resources", Description = "Manages employee relations, onboarding, and internal support." },
                    new Department { Name = "Finance", Description = "Manages accounting, budgets, payroll, and billing." },
                    new Department { Name = "Logistics", Description = "Handles transportation, shipping, and raw material receipt." }
                };

                context.Departments.AddRange(departments);
                context.SaveChanges();
            }

            // Seed Products if empty
            if (!context.Products.Any())
            {
                var products = new Product[]
                {
                    new Product { Name = "OPC 53 Grade", Grade = "OPC", Description = "Ordinary Portland Cement for high strength concrete structures.", AvailableStock = 1200, PricePerUnit = 850.00m },
                    new Product { Name = "OPC 43 Grade", Grade = "OPC", Description = "General purpose cement for all RCC structures.", AvailableStock = 800, PricePerUnit = 810.00m },
                    new Product { Name = "PPC (Portland Pozzolana)", Grade = "PPC", Description = "Eco-friendly cement for plastering and general masonry.", AvailableStock = 1500, PricePerUnit = 780.00m },
                    new Product { Name = "PSC (Portland Slag)", Grade = "PSC", Description = "Sulfate resisting cement ideal for foundations and coastal work.", AvailableStock = 450, PricePerUnit = 790.00m }
                };

                context.Products.AddRange(products);
                context.SaveChanges();
            }

            // Seed Raw Materials if empty
            if (!context.RawMaterials.Any())
            {
                var rawMaterials = new RawMaterial[]
                {
                    new RawMaterial { Name = "Limestone", SupplierName = "Hetauda Mines Pvt. Ltd.", AvailableQuantity = 15000, Unit = "Ton" },
                    new RawMaterial { Name = "Clay", SupplierName = "Local Excavators", AvailableQuantity = 4200, Unit = "Ton" },
                    new RawMaterial { Name = "Gypsum", SupplierName = "Bhutan Gypsum Co.", AvailableQuantity = 850, Unit = "Ton" },
                    new RawMaterial { Name = "Coal", SupplierName = "Indo-Coal Imports", AvailableQuantity = 3500, Unit = "Ton" },
                    new RawMaterial { Name = "Iron Ore", SupplierName = "Siddhartha Minerals Ltd.", AvailableQuantity = 600, Unit = "Ton" }
                };

                context.RawMaterials.AddRange(rawMaterials);
                context.SaveChanges();
            }
        }
    }
}
