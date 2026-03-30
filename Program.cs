//1-- > her biri iki parametr qebul eden ve riyazi emeliyyatlari yerine yetiren metod yaziriq
class Program
{
    public static void Main()
    {
        double netice = Vur(1.8, 8);

        Console.WriteLine(netice);
    }

    static double Topla(double a, double b)
    {
        return a + b;
    }
    static double Cix(double a, double b)
    {
        return a - b;
    }
    static double Vur(double a, double b)
    {
        return a * b;
    }
    static double Bol(double a, double b)

    {
        if (b != 0)
        {
            return a / b;
        }
        return 0;


    }
}



