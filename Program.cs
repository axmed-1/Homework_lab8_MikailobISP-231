using System;
using MyApp.Models;

//1 
class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {Year}, Пробег: {Mileage} км");
    }
}

//Задание 2 
struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public double DistanceTo(Point other)
    {
        int dx = X - other.X;
        int dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

//Задание 3 

namespace MyApp.Models
{
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public void ShowInfo()
        {
            Console.WriteLine($"Имя: {Name}, Почта: {Email}, Активен: {IsActive}");
        }
    }
}

// задание4
class ValueChecker
{
    public void CheckType(object input)
    {
        if (input == null)
        {
            Console.WriteLine("Передано значение null (ссылочный тип).");
            return;
        }

        Type t = input.GetType();
        if (t.IsValueType)
            Console.WriteLine($"{t.Name} — это значимый тип.");
        else
            Console.WriteLine($"{t.Name} — это ссылочный тип.");
    }
}

//задание 5 

namespace MyOwnNamespace
{
    class System
    {
        public static void SayHello()
        {
            Console.WriteLine("Привет из моего класса System!");
        }
    }
}

// задание 6 
class Rectangle
{
    private int width;
    private int height;

    public int Width
    {
        get { return width; }
        set { width = (value > 0) ? value : 1; }
    }

    public int Height
    {
        get { return height; }
        set { height = (value > 0) ? value : 1; }
    }

    public int Area
    {
        get { return width * height; }
    }
}


class Program
{
    static void Main()
    {
        Car car1 = new Car { Brand = "Bmw", Model = "M5F90", Year = 2021, Mileage = 120000 };
        Car car2 = new Car { Brand = "Lada", Model = "Priora", Year = 2018, Mileage = 65000 };
        car1.PrintInfo();
        car2.PrintInfo();
        Point p1 = new Point(52, 60);
        Point p2 = new Point(23, 34);
        Console.WriteLine($"Расстояние между точками: {p1.DistanceTo(p2):F2}");

       
        User usr = new User { Name = "Ахмед", Email = "Akhmed@mail.ru", IsActive = true };
        usr.ShowInfo();

        
        ValueChecker vc = new ValueChecker();
        vc.CheckType(005);
        vc.CheckType("строка");

      
        MyOwnNamespace.System.SayHello();
        global::System.Console.WriteLine("Это вывод через global::System.Console");

 
        Rectangle rect = new Rectangle();
        rect.Width = 5;
        rect.Height = -3; 
        Console.WriteLine($"Ширина: {rect.Width}, Высота: {rect.Height}, Площадь: {rect.Area}");
    }
}
