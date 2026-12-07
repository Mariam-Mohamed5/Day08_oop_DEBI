
#region prolem01
//using System;

//interface IVehicle
//{
//    void StartEngine();
//    void StopEngine();
//}

//class Car : IVehicle
//{
//    public void StartEngine()
//    {
//        Console.WriteLine("Car engine started");
//    }

//    public void StopEngine()
//    {
//        Console.WriteLine("Car engine stopped");
//    }
//}

//class Bike : IVehicle
//{
//    public void StartEngine()
//    {
//        Console.WriteLine("Bike engine started");
//    }

//    public void StopEngine()
//    {
//        Console.WriteLine("Bike engine stopped");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        IVehicle car = new Car();
//        IVehicle bike = new Bike();

//        car.StartEngine();
//        car.StopEngine();

//        bike.StartEngine();
//        bike.StopEngine();
//    }
//}
//Answer:
//Coding against an interface provides flexibility, loose coupling, and easier maintenance. It allows different classes to implement the same interface without changing the main code. 
#endregion

#region problem02
//using System;

//abstract class Shape
//{
//    public abstract double GetArea();

//    public void Display()
//    {
//        Console.WriteLine("This is a shape");
//    }
//}

//class Rectangle : Shape
//{
//    public double Width;
//    public double Height;

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public override double GetArea()
//    {
//        return Width * Height;
//    }
//}

//class Circle : Shape
//{
//    public double Radius;

//    public Circle(double radius)
//    {
//        Radius = radius;
//    }

//    public override double GetArea()
//    {
//        return Math.PI * Radius * Radius;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Shape r = new Rectangle(5, 4);
//        Shape c = new Circle(3);

//        r.Display();
//        Console.WriteLine("Rectangle Area: " + r.GetArea());

//        c.Display();
//        Console.WriteLine("Circle Area: " + c.GetArea());
//    }
//}
//Answer:
//We should prefer an abstract class when related classes share common attributes, fields, constructors, or implemented methods. It allows code reuse and provides a common base for derived classes.

#endregion

#region problem03
//using System;

//class Product : IComparable<Product>
//{
//    public int Id;
//    public string Name;
//    public double Price;

//    public Product(int id, string name, double price)
//    {
//        Id = id;
//        Name = name;
//        Price = price;
//    }

//    public int CompareTo(Product other)
//    {
//        return Price.CompareTo(other.Price);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Product[] products =
//        {
//            new Product(1, "Laptop", 15000),
//            new Product(2, "Mouse", 300),
//            new Product(3, "Keyboard", 700)
//        };

//        Array.Sort(products);

//        foreach (Product p in products)
//        {
//            Console.WriteLine(p.Id + " " + p.Name + " " + p.Price);
//        }
//    }
//}
//Answer:

//IComparable allows objects to define their natural sorting order. It makes sorting easier using Array.Sort() and allows developers to sort custom objects based on specific attributes. 
#endregion

#region problem04
//using System;
//using System.Collections.Generic;

//class Student
//{
//    public int Id;
//    public string Name;
//    public double Grade;
//    public List<string> Subjects;

//    public Student(int id, string name, double grade)
//    {
//        Id = id;
//        Name = name;
//        Grade = grade;
//        Subjects = new List<string>();
//    }

//    public Student(Student s)
//    {
//        Id = s.Id;
//        Name = s.Name;
//        Grade = s.Grade;
//        Subjects = new List<string>(s.Subjects);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Student original = new Student(1, "Mariam", 90);
//        original.Subjects.Add("Programming");

//        Student shallowCopy = original;
//        Student deepCopy = new Student(original);

//        original.Subjects.Add("Database");

//        Console.WriteLine("Original: " + original.Subjects.Count);
//        Console.WriteLine("Shallow Copy: " + shallowCopy.Subjects.Count);
//        Console.WriteLine("Deep Copy: " + deepCopy.Subjects.Count);
//    }
//}
//Answer:
//The primary purpose of a copy constructor is to create a new object by copying the values of an existing object. It can be used to create shallow or deep copies. 
#endregion

#region problem05
//using System;

//interface IWalkable
//{
//    void Walk();
//}

//class Robot : IWalkable
//{
//    void IWalkable.Walk()
//    {
//        Console.WriteLine("Robot is walking using interface");
//    }

//    public void Walk()
//    {
//        Console.WriteLine("Robot is walking using its own method");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Robot robot = new Robot();

//        robot.Walk();

//        IWalkable w = robot;
//        w.Walk();
//    }
//}
//Answer:
//Explicit interface implementation allows a class to provide different implementations for methods with the same name from different interfaces. It also prevents interface methods from being accessed directly through the class object. 
#endregion

#region problem06
//using System;

//struct Account
//{
//    private int AccountId;
//    private string AccountHolder;
//    private double Balance;

//    public int Id
//    {
//        get { return AccountId; }
//        set { AccountId = value; }
//    }

//    public string Holder
//    {
//        get { return AccountHolder; }
//        set { AccountHolder = value; }
//    }

//    public double AccountBalance
//    {
//        get { return Balance; }
//        set
//        {
//            if (value >= 0)
//                Balance = value;
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Account account = new Account();

//        account.Id = 101;
//        account.Holder = "Mariam";
//        account.AccountBalance = 5000;

//        Console.WriteLine("Account ID: " + account.Id);
//        Console.WriteLine("Account Holder: " + account.Holder);
//        Console.WriteLine("Balance: " + account.AccountBalance);
//    }
//}
//Answer:
//Both structs and classes support encapsulation using private fields and public properties.The main difference is that structs are value types, while classes are reference types. 
#endregion

#region problem07
// Question 7 

//Answer:

//Abstraction is an OOP principle that focuses on showing only essential information and hiding unnecessary implementation details.

//Encapsulation protects data by restricting direct access to fields and allowing controlled access through methods and properties.

//Both principles help reduce complexity, improve security, and make code easier to maintain. 
#endregion

#region problem08

//using System;

//interface ILogger
//{
//    void Log()
//    {
//        Console.WriteLine("Default logging implementation");
//    }
//}

//class ConsoleLogger : ILogger
//{
//    public void Log()
//    {
//        Console.WriteLine("Console Logger implementation");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        ILogger logger = new ConsoleLogger();

//        logger.Log();
//    }
//}
//Answer:

//Default interface implementations allow developers to add new methods to existing interfaces without forcing all implementing classes to implement those methods. This improves backward compatibility and reduces code changes. 
#endregion

#region problem09
//using System;

//class Book
//{
//    public string Title;
//    public string Author;

//    public Book()
//    {
//        Title = "Unknown";
//        Author = "Unknown";
//    }

//    public Book(string title)
//    {
//        Title = title;
//        Author = "Unknown";
//    }

//    public Book(string title, string author)
//    {
//        Title = title;
//        Author = author;
//    }

//    public void Display()
//    {
//        Console.WriteLine("Title: " + Title);
//        Console.WriteLine("Author: " + Author);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Book book1 = new Book();
//        Book book2 = new Book("C# Programming");
//        Book book3 = new Book("OOP Concepts", "John");

//        book1.Display();
//        book2.Display();
//        book3.Display();
//    }
//}
//Answer:

//Constructor overloading allows creating objects in different ways by providing multiple constructors with different parameters. It makes classes more flexible and allows developers to initialize objects with different amounts of information. 
#endregion

