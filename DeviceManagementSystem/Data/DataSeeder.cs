using Microsoft.EntityFrameworkCore;
using DeviceManagementSystem.Models;

namespace DeviceManagementSystem.Data
{
    public static class DataSeeder
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Seed categories
                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(
                        new Category { CategoryName = "Printer" },
                        new Category { CategoryName = "Laptop" },
                        new Category { CategoryName = "Switch" },
                        new Category { CategoryName = "Screen" },
                        new Category { CategoryName = "PC" }
                    );
                    context.SaveChanges();
                }

                // Seed property items
                if (!context.PropertyItems.Any())
                {
                    context.PropertyItems.AddRange(
                        new PropertyItem { PropertyDescription = "IP" },
                        new PropertyItem { PropertyDescription = "Is Color" },
                        new PropertyItem { PropertyDescription = "Brand" },
                        new PropertyItem { PropertyDescription = "Processor" },
                        new PropertyItem { PropertyDescription = "HD" },
                        new PropertyItem { PropertyDescription = "Ram" },
                        new PropertyItem { PropertyDescription = "Display" },
                        new PropertyItem { PropertyDescription = "Current User" },
                        new PropertyItem { PropertyDescription = "Ports" },
                        new PropertyItem { PropertyDescription = "Speed" },
                        new PropertyItem { PropertyDescription = "MAC Address" },
                        new PropertyItem { PropertyDescription = "Operating System" },
                        new PropertyItem { PropertyDescription = "Dimensions" }
                    );
                    context.SaveChanges();
                }

                // Seed category-property relationships
                if (!context.CategoryProperties.Any())
                {
                    // Printer properties
                    context.CategoryProperties.AddRange(
                        new CategoryProperty { CategoryId = 1, PropertyItemId = 1 }, // IP
                        new CategoryProperty { CategoryId = 1, PropertyItemId = 2 }, // Is Color
                        new CategoryProperty { CategoryId = 1, PropertyItemId = 3 }, // Brand

                        // Laptop properties
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 1 }, // IP
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 3 }, // Brand
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 4 }, // Processor
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 5 }, // HD
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 6 }, // Ram
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 7 }, // Display
                        new CategoryProperty { CategoryId = 2, PropertyItemId = 8 }, // Current User

                        // Switch properties
                        new CategoryProperty { CategoryId = 3, PropertyItemId = 1 }, // IP
                        new CategoryProperty { CategoryId = 3, PropertyItemId = 3 }, // Brand
                        new CategoryProperty { CategoryId = 3, PropertyItemId = 9 }, // Ports
                        new CategoryProperty { CategoryId = 3, PropertyItemId = 10 }, // Speed

                        // Screen properties
                        new CategoryProperty { CategoryId = 4, PropertyItemId = 3 }, // Brand
                        new CategoryProperty { CategoryId = 4, PropertyItemId = 7 }, // Display
                        new CategoryProperty { CategoryId = 4, PropertyItemId = 13 }, // Dimensions

                        // PC properties
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 1 }, // IP
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 3 }, // Brand
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 4 }, // Processor
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 5 }, // HD
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 6 }, // Ram
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 11 }, // MAC Address
                        new CategoryProperty { CategoryId = 5, PropertyItemId = 12 }  // Operating System
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}