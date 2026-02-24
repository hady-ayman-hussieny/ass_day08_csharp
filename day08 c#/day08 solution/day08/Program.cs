using day08.part02;
using System;
using System.Drawing;
using System.Threading.Channels;

namespace day08
{
    public class Program
    {
        static void Main()
        {
            #region part 01
            #region problem01


            //    // We can store different types in a list of the interface type
            //    IVehicle myCar = new Car();
            //    IVehicle myBike = new Bike();

            //    Console.WriteLine("--- Testing the Car ---");
            //    TestVehicle(myCar);

            //    Console.WriteLine("\n--- Testing the Bike ---");
            //    TestVehicle(myBike);


            //// This method doesn't care if it's a car or bike, as long as it's an IVehicle
            //static void TestVehicle(IVehicle vehicle)
            //{
            //    vehicle.StartEngine();
            //    vehicle.StopEngine();
            //}
            #endregion

            #region Question01
            //1. Decoupling (The "Plug-and-Play" Factor)
            //2. Easier Testing (Mocking)
            //3. Comparison at a  Glance
            //4. Real-World Example: The "Notification" System
            #endregion

            #region problem02


            //Shape rect = new Rectangle { Name = "Living Room", Width = 5, Height = 4 };
            //Shape circ = new Circle { Name = "Dining Table", Radius = 1.5 };

            //rect.Display();
            //circ.Display();


            #endregion

            #region Question02
            //1. When you want to share "Base Logic" (Code Reuse)
            //2. When you need to store "State" (Fields)
            //3. The "Is-A" vs. "Can-Do" Relationship
            //4. Versioning and Future-Proofing
            #endregion

            #region problem03
            //    Product[] products = new Product[]
            //{
            //    new Product { Id = 1, Name = "Laptop", Price = 999.99 },
            //    new Product { Id = 2, Name = "Mouse", Price = 25.50 },
            //    new Product { Id = 3, Name = "Monitor", Price = 150.00 },
            //    new Product { Id = 4, Name = "Keyboard", Price = 45.00 }
            //};

            //    Console.WriteLine("Before Sorting:");
            //    foreach (var p in products) Console.WriteLine(p);
            //    Array.Sort(products);

            //    Console.WriteLine("\nAfter Sorting (By Price):");
            //    foreach (var p in products) Console.WriteLine(p);
            #endregion

            #region Question03
            //1. Unified Interface for Algorithms
            //2. Consistency Across the App
            //3. Separation of Concerns

            #endregion

            #region problem04

            //Student original = new Student(101, "Alice", 95.5);

            //Student shallow = original;

            //Student deep = new Student(original);

            //Console.WriteLine("--- Initial State ---");
            //original.Display("Original");
            //shallow.Display("Shallow ");
            //deep.Display("Deep    ");


            //Console.WriteLine("\n--- After Modifying Original Name to 'Bob' ---");
            //original.Name = "Bob";

            //original.Display("Original");
            //shallow.Display("Shallow ");
            //deep.Display("Deep    ");
            #endregion

            #region Question04
            // Breaking the Reference Link and Readability:     
            #endregion

            #region problem05
            //Robot myRobot = new Robot();
            //Console.WriteLine("--- Calling through Class Reference ---");
            //myRobot.Walk();
            //Console.WriteLine("\n--- Calling through Interface Reference ---");
            //IWalkable walkableRobot = myRobot;
            //walkableRobot.Walk();

            #endregion

            #region Question05
            //1. The Scenario: Method Collision
            //2. The Solution: Explicit Implementation
            //3. How it Resolves the Conflict

            #endregion

            #region problem06
            //Account myAccount = new Account(1001, "Jane Doe", 500.00m);

            //Console.WriteLine("--- Initial Account State ---");
            //myAccount.DisplayAccountInfo();

            //myAccount.Balance += 150.25m;
            //myAccount.AccountHolder = "Jane Smith";

            //Console.WriteLine("\n--- Updated Account State ---");
            //myAccount.DisplayAccountInfo();

            //try
            //{
            //    Console.WriteLine("\nAttempting to set a negative balance...");
            //    myAccount.Balance = -100;
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}
            #endregion

            #region Question06
            //Structs (Independent): If you have an Account struct and you assign accountB = accountA, modifying accountB
            //will never trigger the validation logic or change the state of accountA. They are separate islands.

            //Classes(Shared): If Account is a class, accountB = accountA means both variables point to the same instance.
            //If you change the balance on accountB, you are changing the "truth" for accountA as well.
            #endregion

            #region problem07

            //ILogger console = new ConsoleLogger();
            //console.Log("Starting the engine...");

            //ILogger fallback = new DefaultLogger();
            //fallback.Log("System check complete.");

            #endregion

            #region Question07
            //1. The "Breaking Change" Solution
            //2. Binary Compatibility
            //3. Graceful Specialization
            #endregion

            #region problem08
            //Console.WriteLine("--- Creating Book 1 ---");
            //Book b1 = new Book();
            //b1.Display();

            //Console.WriteLine("\n--- Creating Book 2 ---");
            //Book b2 = new Book("The Great Gatsby");
            //b2.Display();

            //Console.WriteLine("\n--- Creating Book 3 ---");
            //Book b3 = new Book("1984", "George Orwell");
            //b3.Display();
            #endregion

            #region Question08
            //1. Flexibility in Object Creation
            //2. Setting "Sane" Defaults
            //3. Improved Code Readability and Intent
            //4. Ensuring Data Integrity
            #endregion
            #endregion

            #region part02
            //Console.WriteLine("--- Square Series (First 10) ---");
            //PrintTenShapes(new SquareSeries());

            //// Part 2: Sorting Shapes
            //Shape[] shapes = {
            //new Shape { Name = "Circle", Area = 50.2 },
            //new Shape { Name = "Square", Area = 16.0 },
            //new Shape { Name = "Rectangle", Area = 25.0 } };
        
            //Array.Sort(shapes);
            //Console.WriteLine("\n--- Sorted Shapes (IComparable) ---");
            //foreach (var s in shapes) Console.WriteLine(s);

            //// Part 4: Selection Sort on generated areas
            //int[] areas = { 50, 16, 25, 100, 4 };
            //SortAlgorithms.SelectionSort(areas);
            //Console.WriteLine("\n--- Custom Selection Sort Result ---");
            //Console.WriteLine(string.Join(", ", areas));

            //// Part 5: Factory Pattern
            //var myRect = ShapeFactory.CreateShape("rectangle", 10, 5);
            //Console.WriteLine($"\n--- Factory Created Shape ---");
            //Console.WriteLine($"Type: {myRect.GetType().Name}, Area: {myRect.CalculateArea()}");


            //static void PrintTenShapes(IShapeSeries series)
            //{
            //    for (int i = 0; i < 10; i++)
            //    {
            //        series.GetNextArea();
            //        Console.Write(series.CurrentShapeArea + " ");
            //    }
            //    Console.WriteLine();
            //    series.ResetSeries();
            //}
            #endregion

        }
        
    }
}
