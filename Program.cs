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

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
