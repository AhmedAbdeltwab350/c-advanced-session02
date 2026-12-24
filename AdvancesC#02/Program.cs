using System.Globalization;

namespace AdvancesC_02

{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // STARTER PRODUCT CATALOG
            // ==========================================

            List<Product> catalog = new List<Product>()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Category = "Electronics",
                Price = 1200,
                Stock = 10
            },

            new Product
            {
                Id = 2,
                Name = "Phone",
                Category = "Electronics",
                Price = 800,
                Stock = 25
            },

            new Product
            {
                Id = 3,
                Name = "T-Shirt",
                Category = "Clothing",
                Price = 30,
                Stock = 100
            },

            new Product
            {
                Id = 4,
                Name = "Jeans",
                Category = "Clothing",
                Price = 60,
                Stock = 50
            },

            new Product
            {
                Id = 5,
                Name = "Chocolate",
                Category = "Food",
                Price = 5,
                Stock = 200
            },

            new Product
            {
                Id = 6,
                Name = "Coffee Beans",
                Category = "Food",
                Price = 15,
                Stock = 80
            },

            new Product
            {
                Id = 7,
                Name = "C# Book",
                Category = "Books",
                Price = 45,
                Stock = 30
            },

            new Product
            {
                Id = 8,
                Name = "Novel",
                Category = "Books",
                Price = 20,
                Stock = 60
            },

            new Product
            {
                Id = 9,
                Name = "Headphones",
                Category = "Electronics",
                Price = 150,
                Stock = 40
            },

            new Product
            {
                Id = 10,
                Name = "Jacket",
                Category = "Clothing",
                Price = 120,
                Stock = 15
            }
        };


            // ==========================================
            // TASK 01: SMART PRODUCT SEARCH
            // ==========================================

            Console.WriteLine("==========================================");
            Console.WriteLine("TASK 01: SMART PRODUCT SEARCH");
            Console.WriteLine("==========================================");

            // Search 1: All Electronics products
            List<Product> electronics = SearchProducts(
                catalog,
                p => p.Category == "Electronics"
            );

            PrintProductList("All Electronics Products", electronics);


            // Search 2: Products cheaper than $50
            List<Product> cheaperProducts = SearchProducts(
                catalog,
                p => p.Price < 50
            );

            PrintProductList("Products Cheaper Than $50", cheaperProducts);


            // Search 3: Products that are in stock
            List<Product> inStockProducts = SearchProducts(
                catalog,
                p => p.Stock > 0
            );

            PrintProductList("Products In Stock", inStockProducts);


            // Search 4: Clothing products under $100
            List<Product> clothingProducts = SearchProducts(
                catalog,
                p => p.Category == "Clothing" && p.Price < 100
            );

            PrintProductList("Clothing Products Under $100", clothingProducts);



            // ==========================================
            // TASK 03.1: PRINT REPORTS
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("TASK 03.1: PRINT REPORTS");
            Console.WriteLine("==========================================");


            // Scenario 1: Short Report
            Console.WriteLine();
            Console.WriteLine("--- Short Report ---");

            PrintReport(
                catalog,
                p => Console.WriteLine(
                    $"{p.Name} - ${FormatPrice(p.Price)}"
                )
            );


            // Scenario 2: Detailed Report
            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");

            PrintReport(
                catalog,
                p => Console.WriteLine(
                    $"[{p.Category}] {p.Name} | Price: ${FormatPrice(p.Price)} | Stock: {p.Stock}"
                )
            );



            // ==========================================
            // TASK 03.2: TRANSFORM PRODUCTS
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("TASK 03.2: TRANSFORM PRODUCTS");
            Console.WriteLine("==========================================");


            // Scenario 3: Summary List
            Console.WriteLine();
            Console.WriteLine("--- Summary List ---");

            List<string> summaryList = TransformProducts(
                catalog,
                p => $"{p.Name} (${FormatPrice(p.Price)})"
            );

            foreach (string item in summaryList)
            {
                Console.WriteLine(item);
            }


            // Scenario 4: Price Labels
            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");

            List<string> priceLabels = TransformProducts(
                catalog,
                p => p.Price > 100 ? "Expensive!" : "Affordable"
            );

            // Each generated label has the same position as its product.
            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine(
                    $"{catalog[i].Name}: {priceLabels[i]}"
                );
            }



            // ==========================================
            // TASK 03.3: FILTER PRODUCTS
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("TASK 03.3: FILTER PRODUCTS");
            Console.WriteLine("==========================================");

            Console.WriteLine();
            Console.WriteLine("--- Low-Stock Alert ---");

            List<Product> lowStockProducts = FilterProducts(
                catalog,
                p => p.Stock < 20
            );

            foreach (Product product in lowStockProducts)
            {
                Console.WriteLine(
                    $"[LOW STOCK] {product.Name}: only {product.Stock} left!"
                );
            }
        }
        // ==========================================
        // TASK 01 METHOD: SEARCH PRODUCTS
        // ==========================================

        /*
           Func<Product, bool> is used because:
           - It receives a Product.
           - It returns true or false.
           - The caller can provide any filter condition
             using a lambda expression.
        */

        static List<Product> SearchProducts(
            List<Product> products,
            Func<Product, bool> filter
        )
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }


        // ==========================================
        // HELPER METHOD TO PRINT SEARCH RESULTS
        // ==========================================

        static void PrintProductList(
            string title,
            List<Product> products
        )
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");

            foreach (Product product in products)
            {
                Console.WriteLine(
                    $"{product.Name} - ${FormatPrice(product.Price)} (Stock: {product.Stock})"
                );
            }
        }


        // ==========================================
        // TASK 03.1 METHOD: PRINT REPORT
        // ==========================================

        /*
           Action<Product> is used because:
           - It receives a Product.
           - It does not return a value.
           - The caller decides what to print
             by passing an action or lambda expression.
        */

        static void PrintReport(
            List<Product> products,
            Action<Product> action
        )
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }


        // ==========================================
        // TASK 03.2 METHOD: TRANSFORM PRODUCTS
        // ==========================================

        /*
           Func<Product, string> is used because:
           - It receives a Product.
           - It returns a transformed string.
           - The caller decides how each product
             should be transformed.
        */

        static List<string> TransformProducts(
            List<Product> products,
            Func<Product, string> transformation
        )
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
            {
                result.Add(transformation(product));
            }

            return result;
        }


        // ==========================================
        // TASK 03.3 METHOD: FILTER PRODUCTS
        // ==========================================

        /*
           Predicate<Product> is used because:
           - It receives a Product.
           - It returns true or false.
           - It is specifically designed for conditions
             that filter objects.
        */

        static List<Product> FilterProducts(
            List<Product> products,
            Predicate<Product> condition
        )
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }


        // ==========================================
        // HELPER METHOD: FORMAT PRICES
        // ==========================================

        static string FormatPrice(double price)
        {
            return price.ToString(
                "0.##",
                CultureInfo.InvariantCulture
            );
        }
    }
}
