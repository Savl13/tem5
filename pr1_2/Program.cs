using System;

class Actor
{
    public string Name { get; set; }

    public Actor(string name)
    {
        Name = name;
    }
}

class Stage
{
    public string Type { get; set; }

    public Stage(string type)
    {
        Type = type;
    }
}

class Audience
{
    public int Count { get; set; }

    public Audience(int count)
    {
        Count = count;
    }
}

class Theater
{
    public string Name { get; set; }

    public Actor[] Actors { get; set; }

    public Stage Stage { get; set; }

    public Audience Audience { get; set; }

    public Theater(string name, Actor[] actors, Audience audience)
    {
        Name = name;
        Actors = actors;
        Audience = audience;

        Stage = new Stage("Основная сцена");
    }

    public void PerformPlay()
    {
        Console.WriteLine($"Театр: {Name}");
        Console.WriteLine($"Сцена: {Stage.Type}");
        Console.WriteLine($"Зрителей: {Audience.Count}");

        Console.WriteLine("Актёры:");
        foreach (var actor in Actors)
        {
            Console.WriteLine($"- {actor.Name}");
        }

        Console.WriteLine("Постановка началась!\n");
    }
}

class Program
{
    static void Main()
    {
        Actor a1 = new Actor("Иван");
        Actor a2 = new Actor("Мария");
        Actor a3 = new Actor("Алексей");

        Theater[] theaters =
        {
            new Theater("Большой театр",
                new Actor[] { a1, a2 },
                new Audience(200)),

            new Theater("Малый театр",
                new Actor[] { a2, a3 },
                new Audience(120))
        };

        foreach (var theater in theaters)
        {
            theater.PerformPlay();
        }
    }
}