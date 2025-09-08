using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShacoRestaurant.Models;
using System.Reflection.Emit;

namespace ShacoRestaurant.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet <Order> Orders { get; set; }
        public DbSet<OrderItem> OrdersItem { get; set; }
        public DbSet<ProductIngredient> productIngredients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductIngredient>()
                   .HasKey(pi => new { pi.ProductId, pi.IngedientId });

            // Configures the relationship from ProductIngredient to Product.
            modelBuilder.Entity<ProductIngredient>()
               .HasOne(pi => pi.Product)
             .WithMany(p => p.ProductIngredients)
             .HasForeignKey(pi => pi.ProductId);

            // Configures the relationship from ProductIngredient to Ingredient.
            modelBuilder.Entity<ProductIngredient>()
                    .HasOne(pi => pi.Ingredient)
                   .WithMany(i => i.ProductIngredients)
                   .HasForeignKey(pi => pi.IngedientId);
            //Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Appetizer" },
                new Category { CategoryId = 2, Name = "Entree" },
                new Category { CategoryId = 3, Name = "Side Dish" },
                new Category { CategoryId = 4, Name = "Dessert" },
                new Category { CategoryId = 5, Name = "Beverage" }
            );

            modelBuilder.Entity<Ingredient>().HasData(
                //add mexican restaurant ingredients here
                new Ingredient { IngredientId = 1, Name = "Beef" },
                new Ingredient { IngredientId = 2, Name = "Chicken" },
                new Ingredient { IngredientId = 3, Name = "Fish" },
                new Ingredient { IngredientId = 4, Name = "Tortilla" },
                new Ingredient { IngredientId = 5, Name = "Lettuce" },
                new Ingredient { IngredientId = 6, Name = "Tomato" }
            );
            modelBuilder.Entity<Product>()
                .HasData(
    new Product
    {
        ProductId = 1,
        Name = "Beef Taco",
        Description = "A delicious beef taco",
        Price = 2.50m,
        Stock = 100,
        CategoryId = 2
    },
    new Product
    {
        ProductId = 2,
        Name = "Chicken Taco",
        Description = "A delicious chicken taco",
        Price = 1.99m,
        Stock = 101,
        CategoryId = 2
    },
    new Product
    {
        ProductId = 3,
        Name = "Fish Taco",
        Description = "A delicious fish taco",
        Price = 3.99m,
        Stock = 100,
        CategoryId = 2
    }
);
            modelBuilder.Entity<ProductIngredient>()
                .HasData(
                new ProductIngredient { ProductId = 1, IngedientId = 1 }
                , new ProductIngredient { ProductId = 1, IngedientId = 4 }
                , new ProductIngredient { ProductId = 1, IngedientId = 5 }
                , new ProductIngredient { ProductId = 1, IngedientId = 6 }
                , new ProductIngredient { ProductId = 2, IngedientId = 2 }
                , new ProductIngredient { ProductId = 2, IngedientId = 4 }
                , new ProductIngredient { ProductId = 2, IngedientId = 5 }
                , new ProductIngredient { ProductId = 2, IngedientId = 6 }
                , new ProductIngredient { ProductId = 3, IngedientId = 3 }
                , new ProductIngredient { ProductId = 3, IngedientId = 4 }
                , new ProductIngredient { ProductId = 3, IngedientId = 5 }
                , new ProductIngredient { ProductId = 3, IngedientId = 6 }
                );

        }
    }
}