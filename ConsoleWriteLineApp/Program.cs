// See https://aka.ms/new-console-template for more information
public class Program
{
    public static void Main(string[] args)
    {
        string client;
        double balance = 23.87;

        string romaTomatoe = "Roma Tomatoe";
        float weightPerUnitTomatoe = 0.60F;
        double quantityTomatoe = 0;

        string onion = "White Onion";
        float weightPerUnitOnion = 0.50F;
        double quantityOnion = 0;

        Console.WriteLine("Type your name ");
        client = Console.ReadLine();
        
        Console.WriteLine("**==== Please digit the amount of tomatoes you want: ");
        string qtyTomatoe = Console.ReadLine();
        quantityTomatoe = Convert.ToDouble(qtyTomatoe);

        Console.WriteLine("**==== Please digit the amount of onions you want: ");
        string qtyOnion = Console.ReadLine();
        quantityOnion = Convert.ToDouble(qtyOnion);

        double totalPurshase = (weightPerUnitTomatoe * quantityTomatoe) + (weightPerUnitOnion * quantityOnion);
        bool hasEnoughMoney = balance >= totalPurshase;
        Console.WriteLine(totalPurshase);
        string printOrder;

        if (hasEnoughMoney)
        {
            balance = balance - totalPurshase;
            printOrder =
            $"*=== Receipt ===*\n" +
            "Item\tTotal Price\n" +
            $"{romaTomatoe} {weightPerUnitTomatoe * quantityTomatoe}\n" +
            $"{onion} {weightPerUnitOnion * quantityOnion}\n" +
            "Current Balance:  $" + balance + " Client " + client;
            Console.WriteLine(printOrder);
        }
        else
        {
             Console.WriteLine("You do not have enough founds");  
        }
             

    }
}
