using System;

class Program
{
    static void ShowTime()
    {
        Console.WriteLine("Поточний час: " + DateTime.Now.ToLongTimeString());
    }

    static void ShowDate()
    {
        Console.WriteLine("Поточна дата: " + DateTime.Now.ToShortDateString());
    }

    static void ShowDay()
    {
        Console.WriteLine("Поточний день: " + DateTime.Now.DayOfWeek);
    }

    static double TriangleArea(double a, double h)
    {
        return a * h / 2;
    }

    static double RectangleArea(double a, double b)
    {
        return a * b;
    }

    static void Main()
    {
        Action time = ShowTime;
        Action date = ShowDate;
        Action day = ShowDay;

        Func<double, double, double> triangle = TriangleArea;
        Func<double, double, double> rectangle = RectangleArea;

        time();
        date();
        day();

        Console.WriteLine("Площа трикутника: " + triangle(10, 5));
        Console.WriteLine("Площа прямокутника: " + rectangle(10, 5));

        Predicate<int> isPositive = x => x > 0;

        Console.WriteLine("Число 5 додатне: " + isPositive(5));
    }
}