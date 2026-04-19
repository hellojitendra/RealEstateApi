using System;
using System.Collections.Generic;
using System.Linq;
using RealEstateApi.Models;

namespace RealEstateApi.Data
{
    public static class SeedData
    {
        public static void Initialize(ApiDbContext context)
        {
            if (context.Categories.Any() || context.Users.Any() || context.Properties.Any())
            {
                return; // DB has been seeded
            }

            var categories = new List<Category>
            {
                new Category { Name = "Apartment", ImageUrl = "https://example.com/images/apartment.jpg" },
                new Category { Name = "House", ImageUrl = "https://example.com/images/house.jpg" },
                new Category { Name = "Plot", ImageUrl = "https://example.com/images/plot.jpg" }
            };

            context.Categories.AddRange(categories);

            var users = new List<User>
            {
                new User { Name = "Alice", Email = "alice@example.com", Phone = "1234567890", Password = "Password123!" },
                new User { Name = "Bob", Email = "bob@example.com", Phone = "0987654321", Password = "Password123!" }
            };

            context.Users.AddRange(users);
            context.SaveChanges();

            var properties = new List<Property>
            {
                new Property { Name = "Sea View Apartment", Detail = "2BHK with sea view", Address = "123 Ocean Drive", ImageUrl = "https://example.com/images/prop1.jpg", Price = 250000, IsTrending = true, CategoryId = categories[0].Id, UserId = users[0].Id },
                new Property { Name = "Cozy Family House", Detail = "4 bedroom family house", Address = "45 Maple Street", ImageUrl = "https://example.com/images/prop2.jpg", Price = 450000, IsTrending = false, CategoryId = categories[1].Id, UserId = users[1].Id }
            };

            context.Properties.AddRange(properties);
            context.SaveChanges();
        }
    }
}
