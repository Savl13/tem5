using System;

interface IWiFiConnection
{
    void Connect();
}

interface IEthernetConnection
{
    void Connect();
}

class NetworkAdapter : IWiFiConnection, IEthernetConnection
{
    void IWiFiConnection.Connect()
    {
        Console.WriteLine("Подключение через WiFi выполнено.\n");
    }

    void IEthernetConnection.Connect()
    {
        Console.WriteLine("Подключение через Ethernet выполнено.\n");
    }
}

class Program
{
    static void Main()
    {
        NetworkAdapter adapter = new NetworkAdapter();

        while (true)
        {
            Console.WriteLine("Выберите тип подключения:");
            Console.WriteLine("1 - WiFi");
            Console.WriteLine("2 - Ethernet");
            Console.WriteLine("0 - Выход");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    IWiFiConnection wifi = adapter;
                    wifi.Connect();
                    break;

                case "2":
                    IEthernetConnection ethernet = adapter;
                    ethernet.Connect();
                    break;

                case "0":
                    Console.WriteLine("Выход из программы.");
                    return;

                default:
                    Console.WriteLine("Неверный ввод.\n");
                    break;
            }
        }
    }
}