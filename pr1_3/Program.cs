using System;

class Medicine
{
    public string Name { get; set; }

    public Medicine(string name)
    {
        Name = name;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Лекарство: {Name}");
    }
}

interface IPill
{
    int TabletCount { get; set; }
}

interface ILiquidMedicine
{
    double Volume { get; set; }
}

class Antibiotic : Medicine, IPill
{
    public int TabletCount { get; set; }

    public Antibiotic(string name, int tabletCount) : base(name)
    {
        TabletCount = tabletCount;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Тип: Таблетки");
        Console.WriteLine($"Количество таблеток: {TabletCount}\n");
    }
}

class CoughSyrup : Medicine, ILiquidMedicine
{
    public double Volume { get; set; }

    public CoughSyrup(string name, double volume) : base(name)
    {
        Volume = volume;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Тип: Сироп");
        Console.WriteLine($"Объём: {Volume} мл\n");
    }
}

class Program
{
    static void Main()
    {
        Medicine[] medicines =
        {
            new Antibiotic("Амоксициллин", 20),
            new CoughSyrup("Бромгексин", 100),
            new Antibiotic("Азитромицин", 10),
            new CoughSyrup("Гербион", 150)
        };

        Console.WriteLine("Выберите действие:");
        Console.WriteLine("1 - Показать все лекарства");
        Console.WriteLine("2 - Только таблетки");
        Console.WriteLine("3 - Только сиропы");

        string choice = Console.ReadLine();

        Console.WriteLine();

        switch (choice)
        {
            case "1":
                foreach (var med in medicines)
                    med.PrintInfo();
                break;

            case "2":
                foreach (var med in medicines)
                    if (med is IPill)
                        med.PrintInfo();
                break;

            case "3":
                foreach (var med in medicines)
                    if (med is ILiquidMedicine)
                        med.PrintInfo();
                break;

            default:
                Console.WriteLine("Неверный выбор");
                break;
        }
    }
}