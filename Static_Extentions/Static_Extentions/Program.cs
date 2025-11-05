namespace Static_Extentions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 3;
            int power = 4;

            int result = a.Power(power);

            Console.WriteLine($"{a}^{power} = {result}");

        }
    }
}
