using System.Linq.Expressions;

internal class Program
{
    public static void Main(string[] args)
    {
        Menu();

    }

    static void Start(int time, int mult)
    {
        int i = 0;


        while (i != time * mult)
        {
            i++;
            Console.WriteLine(i);
            Thread.Sleep(1000);
            Console.Clear();
        }
        Console.WriteLine("cabo");
    }

    static void Menu()
    {
        Console.Clear();
        Console.WriteLine("temporizador");
        Console.WriteLine("digite S para Segundos => 10s = 10 segundos");
        Console.WriteLine("digite M para Minutos => 10m = 10 minutos");
        Console.WriteLine("--------");

        string res = Console.ReadLine().ToLower();

        int mult;
        if ("m" == res.Substring(res.Length - 1, 1))
            mult = 60;
        else
            mult = 1;

        Start(int.Parse(res.Substring(0, res.Length - 1)), mult);

    }

}