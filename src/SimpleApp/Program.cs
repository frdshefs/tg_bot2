class Program
{
    static void Main()
    {
        var calculator = new Calculator();
        
        Console.WriteLine("Простой калькулятор для уведомлений");
        Console.WriteLine("=====================================");
        
        // Демонстрация работы
        Console.WriteLine($"5 + 3 = {calculator.Add(5, 3)}");
        Console.WriteLine($"10 / 2 = {calculator.Divide(10, 2)}");
        Console.WriteLine($"7 простое число? {calculator.IsPrime(7)}");
        Console.WriteLine($"8 четное число? {calculator.IsEven(8)}");
        
        Console.WriteLine("\nПриложение готово к работе!");
        Console.WriteLine("Результаты будут отправлены в Telegram!");
    }
}
