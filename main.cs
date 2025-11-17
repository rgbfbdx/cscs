using System;

class Instrument
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string HistoryText { get; set; }

    public Instrument(string name, string desc, string history)
    {
        Name = name;
        Description = desc;
        HistoryText = history;
    }

    public virtual void Sound() { }
    public virtual void Show() => Console.WriteLine("Інструмент: " + Name);
    public virtual void Desc() => Console.WriteLine("Опис: " + Description);
    public virtual void History() => Console.WriteLine("Історія: " + HistoryText);
}

class Skripka : Instrument
{
    public Skripka() : base("Скрипка", "Струнний інструмент з смичком.", "З'явилась у XVI столітті в Італії.") { }
    public override void Sound() => Console.Beep(700, 300);
}

class Trombon : Instrument
{
    public Trombon() : base("Тромбон", "Мідний духовий інструмент.", "Відомий з XV століття.") { }
    public override void Sound() => Console.Beep(250, 400);
}

class Ukulele : Instrument
{
    public Ukulele() : base("Укулеле", "Гавайська чотириструнна гітара.", "Створена наприкінці XIX століття на Гаваях.") { }
    public override void Sound() => Console.Beep(500, 300);
}

class Violonchel : Instrument
{
    public Violonchel() : base("Віолончель", "Великий смичковий струнний інструмент.", "З'явилась у XVI столітті як басова скрипка.") { }
    public override void Sound() => Console.Beep(150, 500);
}

class Program
{
    static void Main()
    {
        Instrument[] list =
        {
            new Skripka(),
            new Trombon(),
            new Ukulele(),
            new Violonchel()
        };

        foreach (var i in list)
        {
            i.Show();
            i.Desc();
            i.History();
            i.Sound();
            Console.WriteLine();
        }
    }
}
