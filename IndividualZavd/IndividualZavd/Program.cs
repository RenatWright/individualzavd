using System;

class Client
{
    public string Name { get; }
    public string AddressFrom { get; }
    public string AddressTo { get; }

    public event Action Event1;
    public event Action Event4;

    public Client(string name, string addressFrom, string addressTo)
    {
        Name = name;
        AddressFrom = addressFrom;
        AddressTo = addressTo;
    }

    public void CallTaxi()
    {
        Event1?.Invoke();
    }

    public void OnEvent1()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{Name} викликав таксі на адресу: {AddressFrom}");
        Console.ResetColor();
    }

    public void OnEvent2()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{Name} сів у таксі");
        Console.ResetColor();
    }

    public void OnEvent3()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{Name} приїхав на адресу: {AddressTo}");
        Console.ResetColor();
        Event4?.Invoke();
    }
}

class Taxi
{
    public event Action Event2;
    public event Action Event3;

    public void OnEvent1()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Таксі прибуло за викликом на адресу 1.");
        Console.ResetColor();
        Event2?.Invoke();
    }

    public void OnEvent2()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Їдемо...");
        Console.ResetColor();
        Event3?.Invoke();
    }

    public void OnEvent3()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Приїхали.");
        Console.ResetColor();
    }

    public void OnEvent4()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Таксі вільно.");
        Console.ResetColor();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть ім'я пасажира: ");
        string name = Console.ReadLine();

        Console.Write("Адреса 1 (звідки їхати): ");
        string addressFrom = Console.ReadLine();

        Console.Write("Адреса 2 (куди їхати): ");
        string addressTo = Console.ReadLine();

        Client client = new Client(name, addressFrom, addressTo);
        Taxi taxi = new Taxi();

        client.Event1 += client.OnEvent1;
        client.Event1 += taxi.OnEvent1;

        taxi.Event2 += client.OnEvent2;
        taxi.Event2 += taxi.OnEvent2;

        taxi.Event3 += taxi.OnEvent3;
        taxi.Event3 += client.OnEvent3;

        client.Event4 += taxi.OnEvent4;

        client.CallTaxi();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n--- Кінець симуляції ---");
        Console.ResetColor();
    }
}
