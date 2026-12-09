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
                Database.EnsureCreated();
                pass = password;
            }

            public DbSet<Product> product { get; set; } = null!;

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseNpgsql($"Host=127.0.0.1;Port=5432;Database=pawnshop;Username=postgres;Password={pass}");
            }
        }

        static void Main(string[] args)
        {
            Console.Write("Password: ");
            string passwd = "";
            ConsoleKeyInfo key;
            while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
                passwd += key.KeyChar;
            Console.WriteLine();

            using (PSContext db = new PSContext(passwd))
            {
                var products = db.product.ToList();
                Console.WriteLine($"Данные получены за {sw.ElapsedMilliseconds} мс");
                Console.WriteLine("List of products:");
                foreach (Product p in products)
                {
                    Console.WriteLine($"{p.product_id}. {p.p_name} | "
                                      + $"{p.p_category} | Количество: {p.p_amount} |"
                                      + $"{p.p_measure_unit} | Статус: {p.p_status}");
                }
            }
        }
    }
}
