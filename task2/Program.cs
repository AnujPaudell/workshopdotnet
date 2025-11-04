// See https://aka.ms/new-console-template for more information
public class Circle
{
    const double Pi = 3.14;
    public static void Main()
    {

        Console.WriteLine(CalculateArea(5));
        Console.WriteLine(CalculateCircumference(5));
    }
    public static double CalculateArea(double radius)
    {
        return Pi * radius * radius;
    }
    public static double CalculateCircumference(double radius)
    {
        return 2* Pi * radius;    }
}