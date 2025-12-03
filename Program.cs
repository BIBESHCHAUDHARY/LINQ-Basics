using System;
using System.Collections.Generic;
using System.Linq;

// Book class for filtering example
public class Book
{
    public string Title { get; set; }
    public decimal Price { get; set; }
    
    public Book(string title, decimal price)
    {
        Title = title;
        Price = price;
    }
}

// Student class for sorting example
public class Student
{
    public string Name { get; set; }
    public int StudentId { get; set; }
    
    public Student(string name, int studentId)
    {
        Name = name;
        StudentId = studentId;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== LINQ Basics Examples ===\n");
        
        // 1. Selecting / Projection
        Console.WriteLine("1. SELECTING / PROJECTION");
        Console.WriteLine("---------------------------");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        Console.WriteLine("Original numbers: " + string.Join(", ", numbers));
        
        // Use LINQ Select to square each number
        var squaredNumbers = numbers.Select(n => n * n);
        
        Console.WriteLine("Squared numbers: " + string.Join(", ", squaredNumbers));
        Console.WriteLine();
        
        // 2. Filtering (Where)
        Console.WriteLine("2. FILTERING (Where)");
        Console.WriteLine("---------------------");
        List<Book> books = new List<Book>
        {
            new Book("Introduction to Programming", 850),
            new Book("Advanced Algorithms", 1200),
            new Book("Data Structures", 950),
            new Book("Machine Learning Basics", 1500),
            new Book("Web Development", 750),
            new Book("Database Systems", 1100)
        };
        
        Console.WriteLine("All books:");
        foreach (var book in books)
        {
            Console.WriteLine($"  - {book.Title}: Rs. {book.Price}");
        }
        
        // Use LINQ Where to filter books priced above Rs. 1000
        var premiumBooks = books.Where(b => b.Price > 1000);
        
        Console.WriteLine("\nPremium books (priced above Rs. 1000):");
        foreach (var book in premiumBooks)
        {
            Console.WriteLine($"  - {book.Title}: Rs. {book.Price}");
        }
        Console.WriteLine();
        
        // 3. Sorting (OrderBy/OrderByDescending)
        Console.WriteLine("3. SORTING (OrderBy/OrderByDescending)");
        Console.WriteLine("---------------------------------------");
        List<Student> students = new List<Student>
        {
            new Student("Ram Shrestha", 101),
            new Student("Sita Maharjan", 102),
            new Student("Hari Thapa", 103),
            new Student("Gita Basnet", 104),
            new Student("Bibek Karki", 105),
            new Student("Anita Tamang", 106),
            new Student("Krishna Gurung", 107),
            new Student("Puja Rai", 108),
            new Student("Nabin Limbu", 109),
            new Student("Saraswati Shrestha", 110)
        };
        
        Console.WriteLine("Original student list:");
        foreach (var student in students)
        {
            Console.WriteLine($"  - {student.Name} (ID: {student.StudentId})");
        }
        
        // Use LINQ OrderBy to sort students alphabetically by name
        var sortedStudents = students.OrderBy(s => s.Name);
        
        Console.WriteLine("\nStudents sorted alphabetically (AAA Scholarship Award):");
        int rank = 1;
        foreach (var student in sortedStudents)
        {
            Console.WriteLine($"  {rank}. {student.Name} (ID: {student.StudentId})");
            rank++;
        }
        Console.WriteLine();
        
        // Bonus: OrderByDescending example
        Console.WriteLine("Students sorted in descending order (Z to A):");
        var descendingStudents = students.OrderByDescending(s => s.Name);
        rank = 1;
        foreach (var student in descendingStudents)
        {
            Console.WriteLine($"  {rank}. {student.Name} (ID: {student.StudentId})");
            rank++;
        }
    }
}
