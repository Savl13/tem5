using System;

abstract class CelestialBody
{
    public string Name { get; set; }

    public CelestialBody(string name)
    {
        Name = name;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Название: {Name}");
        Console.WriteLine($"Тип: {GetType().Name}");
    }
}

class Planet : CelestialBody
{
    public double Radius { get; set; }

    public Planet(string name, double radius) : base(name)
    {
        Radius = radius;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Радиус: {Radius} км\n");
    }
}

class Star : CelestialBody
{
    public double Temperature { get; set; }

    public Star(string name, double temperature) : base(name)
    {
        Temperature = temperature;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Температура: {Temperature} K\n");
    }
}

class Asteroid : CelestialBody
{
    public double Size { get; set; }

    public Asteroid(string name, double size) : base(name)
    {
        Size = size;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"Размер: {Size} м\n");
    }
}

class Program
{
    static void Main()
    {
        CelestialBody[] bodies =
        {
            new Planet("Земля", 6371),
            new Star("Солнце", 5778),
            new Asteroid("Церера", 946000)
        };

        foreach (var body in bodies)
        {
            body.PrintInfo();
        }
    }
}