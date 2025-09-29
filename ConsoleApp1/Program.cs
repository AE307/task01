namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your favorite food: ");
            Food food1;
            bool isParsed;
            isParsed=Enum.TryParse(Console.ReadLine(), out food1);  
            if (isParsed)
            {
                Console.WriteLine($"You choose: {food1}");
            }
            else
            {
                Console.WriteLine("That food is not on the menu!");
            }

        }
    }
}
