using System;

// This interface defines a method that must be implemented
interface IQuittable
{
    void Quit(); // Method with no return value
}

// Employee class implements the IQuittable interface
class Employee : IQuittable
{
    // Property to store employee name
    public string Name;

    // Implementing the Quit method from interface
    public void Quit()
    {
        // This will display a message when employee quits
        Console.WriteLine(Name + " has quit the job.");
    }
}

// Main program class
class Program
{
    static void Main()
    {
        // Creating an Employee object
        Employee emp = new Employee();

        // Assigning name to employee
        emp.Name = "Employee1";

        // Using polymorphism: interface reference holding Employee object
        IQuittable q = emp;

        // Calling Quit method using interface reference
        q.Quit();

        // Keeps console open
        Console.ReadKey();
    }
}