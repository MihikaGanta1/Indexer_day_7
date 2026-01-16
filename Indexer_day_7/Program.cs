using System;

#region Employee Management
class Employee
{
    // Properties
    public int EmployeeId { get; set; }
    public string Name { get; set; }
    public string Designation { get; set; }
    private bool[] attendance = new bool[5]; // 5 working days

    // Indexer
   
    public bool this[int day]
    {
        get
        {
            if (day >= 0 && day < attendance.Length)
                return attendance[day];
            else
                return false;
        }
        set
        {
            if (day >= 0 && day < attendance.Length)
                attendance[day] = value;
        }
    }
}
class Product
{
 //properties
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public double Price { get; set; }
    private int[] ratings = new int[5];

    // indexer
    public int this[int customerIndex]
    {
        get
        {
            if (customerIndex >= 0 && customerIndex < ratings.Length)
                return ratings[customerIndex];
            else
                return 0;
        }
        set
        {
            if (customerIndex >= 0 && customerIndex < ratings.Length)
                ratings[customerIndex] = value;
        }
    }
}
#endregion

class Program
{
    static void Main()
    {
        // ---------------- EMPLOYEE MANAGEMENT ----------------
        Employee emp = new Employee();

        Console.Write("Enter Employee ID: ");
        emp.EmployeeId = int.Parse(Console.ReadLine());

        Console.Write("Enter Employee Name: ");
        emp.Name = Console.ReadLine();

        Console.Write("Enter Designation: ");
        emp.Designation = Console.ReadLine();

        Console.WriteLine("\nEnter Attendance (1 = Present, 0 = Absent):");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Day {i + 1}: ");
            emp[i] = Console.ReadLine() == "1";
        }

        // ---------------- E-COMMERCE ----------------
        Product product = new Product();

        Console.Write("\nEnter Product ID: ");
        product.ProductId = int.Parse(Console.ReadLine());

        Console.Write("Enter Product Name: ");
        product.ProductName = Console.ReadLine();

        Console.Write("Enter Product Price: ");
        product.Price = double.Parse(Console.ReadLine());

        Console.WriteLine("\nEnter Customer Ratings (1 to 5):");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Customer {i + 1} Rating: ");
            product[i] = int.Parse(Console.ReadLine());
        }
    }
}
