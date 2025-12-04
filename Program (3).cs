using System;
using System.Linq;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        // 1: проверка числа на число Фибоначчи
        int[] numbers = {
            1,
            2,
            3,
            4,
            5,
            8,
            13,
            14,
            21
        };
        foreach(var n in numbers)
        Console.WriteLine($ "{n} является числом Фибоначчи: {n.IsFibonacci()}");
        // 2: количество слов в строке
        string text = "Привет как дела";
        Console.WriteLine($ "Количество слов: {text.WordCount()}");
        // 3: длина последнего слова
        Console.WriteLine($ "Длина последнего слова: {text.LastWordLength()}");
        // 4: проверка скобок
        string brackets = "( [ ] )";
        Console.WriteLine($ "Строка '{brackets}' валидна: {brackets.IsValidBrackets()}");
        // 5: фильтрация массива по предикату
        int[] arr = {
            1,
            2,
            3,
            4,
            5,
            6
        };
        int[] evens = arr.Filter(n => n % 2 == 0);
        Console.WriteLine("Четные элементы: " + string.Join(", ", evens));
        // 6: Дневная температура
        DayTemperature[] temps = {
            new DayTemperature(10, 2),
            new DayTemperature(15, 5),
            new DayTemperature(20, 10)
        };
        var dayMaxDiff = temps.MaxDifference();
        Console.WriteLine($ "День с максимальной разницей: {dayMaxDiff.Item1}, разница: {dayMaxDiff.Item2}");
        // 7: оценки студента
        StudentGrade[] grades = {
            new StudentGrade("Иван", new int[]
            {
                4,
                5,
                3
            }),
            new StudentGrade("Мария", new int[]
            {
                5,
                5,
                4
            }),
            new StudentGrade("Сергей", new int[]
            {
                3,
                4,
                3
            })
        };
        var studentMax = grades.StudentWithMaxAvg();
        Console.WriteLine($ "Студент с максимальной средней оценкой: {studentMax.Name}, средняя: {studentMax.AverageGrade:F2}");
        // 8: Point3D
        Point3D[] points = {
            new Point3D(0, 0, 0),
            new Point3D(1, 2, 2),
            new Point3D(3, 1, 4)
        };
        var maxDistInfo = points.MaxDistance();
        Console.WriteLine($ "Максимальное расстояние: {maxDistInfo.Distance:F2} между точками {maxDistInfo.PointA} и {maxDistInfo.PointB}");
        // 9: Fraction
        Fraction[] fractions = {
            new Fraction(1, 2),
            new Fraction(3, 4),
            new Fraction(2, 3)
        };
        Console.WriteLine("Минимальная дробь: " + fractions.MinFraction());
        Console.WriteLine("Максимальная дробь: " + fractions.MaxFraction());
    }
}
// 1
public static class IntExtensions
{
    public static bool IsFibonacci(this int n)
    {
        int a = 0, b = 1;
        if (n == 0 || n == 1) return true;
        while (b < n)
        {
            int t = a + b;
            a = b;
            b = t;
        }
        return b == n;
    }
}
// 2,3,4
public static class StringExtensions
{
    public static int WordCount(this string str) => str.Split(new char[]
    {
        ' ',
        '\t',
        '\n'
    }, StringSplitOptions.RemoveEmptyEntries).Length;
    public static int LastWordLength(this string str)
    {
        var words = str.Split(new char[]
        {
            ' ',
            '\t',
            '\n'
        }, StringSplitOptions.RemoveEmptyEntries);
        return words.Length == 0 ? 0 : words[ ^ 1].Length;
    }
    public static bool IsValidBrackets(this string str)
    {
        var stack = new Stack < char > ();
        foreach(var c in str)
        {
            if (c == '(' || c == '[') stack.Push(c);
            else if (c == ')' || c == ']')
            {
                if (stack.Count == 0) return false;
                var open = stack.Pop();
                if ((c == ')' && open != '(') || (c == ']' && open != '[')) return false;
            }
        }
        return stack.Count == 0;
    }
}
// 5
public static class ArrayExtensions
{
    public static int[] Filter(this int[] arr, Predicate < int > predicate)
    {
        List < int > result = new List < int > ();
        foreach(var n in arr) if (predicate(n)) result.Add(n);
        return result.ToArray();
    }
}
// 6
public record DayTemperature(int Max, int Min);
public static class TemperatureExtensions
{
    public static(DayTemperature, int) MaxDifference(this DayTemperature[] days)
    {
        int maxDiff = int.MinValue;
        DayTemperature dayMax = null;
        foreach(var d in days)
        {
            int diff = d.Max - d.Min;
            if (diff > maxDiff)
            {
                maxDiff = diff;
                dayMax = d;
            }
        }
        return (dayMax, maxDiff);
    }
}
// 7
public record StudentGrade(string Name, int[] Grades)
{
    public double AverageGrade => Grades.Average();
}
public static class StudentExtensions
{
    public static StudentGrade StudentWithMaxAvg(this StudentGrade[] students)
    {
        return students.OrderByDescending(s => s.AverageGrade).First();
    }
}
// 8
public record Point3D(double X, double Y, double Z);
public static class Point3DExtensions
{
    public static(Point3D PointA, Point3D PointB, double Distance) MaxDistance(this Point3D[] points)
    {
        double maxDist = 0;
        Point3D a = null, b = null;
        for (int i = 0; i < points.Length; i++)
            for (int j = i + 1; j < points.Length; j++)
            {
                double d = Math.Sqrt(Math.Pow(points[i].X - points[j].X, 2) + Math.Pow(points[i].Y - points[j].Y, 2) + Math.Pow(points[i].Z - points[j].Z, 2));
                if (d > maxDist)
                {
                    maxDist = d;
                    a = points[i];
                    b = points[j];
                }
            }
        return (a, b, maxDist);
    }
}
// 9
public record Fraction(int Numerator, int Denominator)
{
    public double Value => (double) Numerator / Denominator;
    public override string ToString() => $ "{Numerator}/{Denominator}";
}
public static class FractionExtensions
{
    public static Fraction MinFraction(this Fraction[] fractions) => fractions.OrderBy(f => f.Value).First();
    public static Fraction MaxFraction(this Fraction[] fractions) => fractions.OrderBy(f => f.Value).Last();
}