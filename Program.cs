class Program
{
    static void Main(string[] args)
    {
        TipCalculator.MainMenu();
    }
    
}

class TipCalculator
{
    public static void MainMenu()
    {
        Console.WriteLine("Welcome to the tip calculator:");
        Console.WriteLine("Enter Bill Total:");
        double billTotal = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter tip percentage");
        double tipPerc = Convert.ToDouble(Console.ReadLine());
        double tipAmount = billTotal * (tipPerc/100);
        Console.WriteLine("Your total tip is:");
        Console.WriteLine(tipAmount.ToString("C"));
        double grandTotal = billTotal + tipAmount;
        Console.WriteLine("Your grand total is:");
        Console.WriteLine(grandTotal.ToString("C"));
    }
}