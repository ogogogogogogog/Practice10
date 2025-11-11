using Practice10;
using System;

class Program
{
    static void Main(string[] args)
    {
        // ===== Задание 1 =====
        var book1 = new Book("Война и мир", 1200);
        var book2 = new Book("1984");
        var book3 = new Book();
        book1.Read();
        book2.Read();
        book3.Read();
        book1.Pages = 0;

        Console.WriteLine();

        // ===== Задание 2 =====
        var emp1 = new Employee("Иван", 80000);
        var emp2 = new Employee("Анна");
        emp1.Work();
        emp2.Work();
        emp1.Salary = -1000;

        Console.WriteLine();

        // ===== Задание 3 =====
        var laptop = new Laptop("Dell", 16, 85);
        laptop.PowerOn();
        laptop.Work();
        laptop.Ram = 0;

        Console.WriteLine();

        // ===== Задание 4 =====
        var p1 = new Point(3.5, 7.2);
        var p2 = new Point(5);
        var p3 = new Point();
        p1.Show();
        p2.Show();
        p3.Show();

        Console.WriteLine();

        // ===== Задание 5 =====
        var cat1 = new Cat("Мурзик", 9);
        var cat2 = new Cat("Барсик");
        cat1.Speak();
        cat1.Meow();
        cat2.Speak();
        cat2.Meow();
        cat2.Meow();

        Console.ReadLine();
    }
}
