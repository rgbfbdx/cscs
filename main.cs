using System;

class BankruptException : ApplicationException
{
    public BankruptException(string msg) : base(msg) { }
}

class Money
{
    private long total; // копійки

    public long Hryvnia => total / 100;
    public long Kopiyka => total % 100;

    public Money(long hrn, long kop)
    {
        total = hrn * 100 + kop;
        if (total < 0) throw new BankruptException("Банкрут!");
    }

    private Money(long totalKop)
    {
        if (totalKop < 0) throw new BankruptException("Банкрут!");
        total = totalKop;
    }

    public override string ToString() => $"{Hryvnia} грн {Kopiyka} коп";

    public static Money operator +(Money a, Money b) =>
        new Money(a.total + b.total);

    public static Money operator -(Money a, Money b) =>
        new Money(a.total - b.total);

    public static Money operator *(Money a, int n) =>
        new Money(a.total * n);

    public static Money operator /(Money a, int n) =>
        new Money(a.total / n);

    public static Money operator ++(Money a) =>
        new Money(a.total + 1);

    public static Money operator --(Money a) =>
        new Money(a.total - 1);

    public static bool operator <(Money a, Money b) => a.total < b.total;
    public static bool operator >(Money a, Money b) => a.total > b.total;
    public static bool operator ==(Money a, Money b) => a.total == b.total;
    public static bool operator !=(Money a, Money b) => a.total != b.total;

    public override bool Equals(object obj) =>
        obj is Money m && m.total == total;

    public override int GetHashCode() => total.GetHashCode();
}

class Program
{
    static void Main()
    {
        Money a = new Money(10, 50);
        Money b = new Money(5, 75);

        while (true)
        {
            Console.WriteLine("\n=== М Е Н Ю ===");
            Console.WriteLine("1. Додати суми (a + b)");
            Console.WriteLine("2. Відняти суми (a - b)");
            Console.WriteLine("3. Множення a * число");
            Console.WriteLine("4. Ділення a / число");
            Console.WriteLine("5. ++a");
            Console.WriteLine("6. --a");
            Console.WriteLine("7. Порівняння a і b");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            try
            {
                int choice = int.Parse(Console.ReadLine());
                if (choice == 0) break;

                switch (choice)
                {
                    case 1:
                        Console.WriteLine(a + b);
                        break;
                    case 2:
                        Console.WriteLine(a - b);
                        break;
                    case 3:
                        Console.Write("Введіть число: ");
                        int m1 = int.Parse(Console.ReadLine());
                        Console.WriteLine(a * m1);
                        break;
                    case 4:
                        Console.Write("Введіть число: ");
                        int m2 = int.Parse(Console.ReadLine());
                        Console.WriteLine(a / m2);
                        break;
                    case 5:
                        a++;
                        Console.WriteLine(a);
                        break;
                    case 6:
                        a--;
                        Console.WriteLine(a);
                        break;
                    case 7:
                        Console.WriteLine($"a == b: {a == b}");
                        Console.WriteLine($"a != b: {a != b}");
                        Console.WriteLine($"a > b:  {a > b}");
                        Console.WriteLine($"a < b:  {a < b}");
                        break;
                }
            }
            catch (BankruptException ex)
            {
                Console.WriteLine("ПОМИЛКА: " + ex.Message);
