namespace week6;

class Program
{
    static void Main(string[] args)
    {
        
        //Task-1
        Rectangle r = new Rectangle { Length = 10, Width = 5 };

        Console.WriteLine("Area of rectangle = " + r.GetArea());
        Console.WriteLine("Perimeter = " + r.GetPerimeter());
        
        //Task-2
        MathOps ops = new MathOps();

        Calculate calcAdd = ops.Add;
        Calculate calcSub = ops.Subtract;

        Console.WriteLine("Add = " + calcAdd(10, 5));
        Console.WriteLine("Subtract = " + calcSub(10, 5));

        Discounts d = new Discounts();

        DiscountStrategy festival = d.FestivalDiscount;
        DiscountStrategy seasonal = d.SeasonalDiscount;
        DiscountStrategy no = d.NoDiscount;

        Console.WriteLine("Festival Discount: " + festival(1000));
        Console.WriteLine("Seasonal Discount: " + seasonal(1000));
        Console.WriteLine("No Discount: " + no(1000));
        
        
        //Task-2.1
        Discounts dis = new Discounts();
        PriceCalculator pc = new PriceCalculator();

        Console.WriteLine(pc.CalculateFinalPrice(1000, d.FestivalDiscount));
        Console.WriteLine(pc.CalculateFinalPrice(1000, d.SeasonalDiscount));
        Console.WriteLine(pc.CalculateFinalPrice(1000, d.NoDiscount));

        // Lambda: 30% off
        Console.WriteLine(pc.CalculateFinalPrice(1000, price => price * 0.70));
        
        
        //Task-3
        NumberProcessor np = new NumberProcessor();

        int[] numbers = { 2, 5, 12, 4, 19, 20 };

        Console.WriteLine("Even numbers:");
        np.ProcessNumbers(numbers, n => n % 2 == 0);

        Console.WriteLine("\nNumbers > 10:");
        np.ProcessNumbers(numbers, n => n > 10);
        
       //Task-4
       // Square numbers
       var nums = new List<int> { 1, 2, 3, 4, 5 };
       var squared = nums.Select(n => n * n);

       Console.WriteLine("Squared:");
       foreach (var s in squared) Console.WriteLine(s);

       // Book Filter
       var books = new List<Book>
       {
           new Book{Name="Book A", Price=800},
           new Book{Name="Book B", Price=1500}
       };

       var premiumBooks = books.Where(b => b.Price > 1000);

       Console.WriteLine("\nPremium Books:");
       foreach (var b in premiumBooks) Console.WriteLine(b.Name);

       // Student Sorting
       var students = new List<Student>
       {
           new Student{Name="Rita"},
           new Student{Name="Anish"},
           new Student{Name="Kajal"}
       };

       var sort = students.OrderBy(s => s.Name);

       Console.WriteLine("\nSorted Students:");
       foreach (var s in sort) Console.WriteLine(s.Name);
       
       
       //Task-5
       // Aggregation
       var cashierSales = new List<CashierSales>
       {
           new CashierSales{Name="A", Sales=1000},
           new CashierSales{Name="B", Sales=5000},
           new CashierSales{Name="C", Sales=3000}
       };

       Console.WriteLine("Total Cashiers: " + cashierSales.Count());
       Console.WriteLine("Total Sales: " + cashierSales.Sum(c => c.Sales));
       Console.WriteLine("Highest Sale: " + cashierSales.Max(c => c.Sales));
       Console.WriteLine("Lowest Sale: " + cashierSales.Min(c => c.Sales));
       Console.WriteLine("Average: " + cashierSales.Average(c => c.Sales));

       // Quantifiers
       var applicants = new List<Applicant>
       {
           new Applicant{Name="A", Age=20},
           new Applicant{Name="B", Age=17},
           new Applicant{Name="C", Age=25}
       };

       Console.WriteLine("Any under 18: " + applicants.Any(a => a.Age < 18));
       Console.WriteLine("All above 16: " + applicants.All(a => a.Age > 16));

       // Song durations
       var songs = new List<Song>
       {
           new Song{DurationSeconds=150},
           new Song{DurationSeconds=260},
           new Song{DurationSeconds=400}
       };

       Console.WriteLine("First Song: " + songs.First().DurationSeconds);
       Console.WriteLine("Last Song: " + songs.Last().DurationSeconds);

       Console.WriteLine("First > 4 min: " +
                         songs.First(s => s.DurationSeconds > 240).DurationSeconds);

       var safe = songs.FirstOrDefault(s => s.DurationSeconds > 600);
       Console.WriteLine("Safe result for >10 min: " +
                         (safe == null ? "None" : safe.DurationSeconds));
       
       //Task-6
       var tours = new List<Tour>
       {
           new Tour{CustomerName="A", Destination="Japan", Price=20000, DurationInDay=7, IsInternational=true},
           new Tour{CustomerName="B", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false},
           new Tour{CustomerName="C", Destination="Thailand", Price=15000, DurationInDay=5, IsInternational=true}
       };

       // Filter
       var filtered = tours.Where(t => t.Price > 10000 && t.DurationInDay > 4);

       // Transform / Project
       var projected = filtered.Select(t => new
       {
           t.CustomerName,
           t.Destination,
           Category = t.IsInternational ? "International" : "Domestic"
       });

       // Sort Category: Domestic first → International
       var sorted = projected
           .OrderBy(p => p.Category)
           .ThenBy(p => tours.First(t => t.CustomerName == p.CustomerName).Price);

       // Display
       Console.WriteLine("Filtered, projected, sorted Tours:\n");
       foreach (var item in sorted)
       {
           Console.WriteLine($"Name: {item.CustomerName}, Destination: {item.Destination}, Category: {item.Category}");
       }
    }
    
}