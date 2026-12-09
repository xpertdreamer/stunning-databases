using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Pawnshop
{
    class Program
    {
        public class Product {
            [Key]
            public long     product_id     { get; set; }
            public string?  p_name         { get; set; }
            public string?  p_category     { get; set; }
            public int      p_amount       { get; set; }
            public string?  p_measure_unit { get; set; }
            public string?  p_status       { get; set; }
        }

        public class PSContext : DbContext {
            private readonly string pass;

            public PSContext(string password)
            {
                pass = password;
            }

            public DbSet<Product> Products { get; set; } = null!;

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseNpgsql($"Host=localhost;Port=5432;Database=pawnshop;Username=postgres;Password={pass}");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
