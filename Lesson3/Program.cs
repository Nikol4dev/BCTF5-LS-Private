namespace Lesson3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("Enter your age: ");

            if (!int.TryParse(Console.ReadLine(), out int age) || age < 0 || age > 120)
            {
                Console.WriteLine("Invalid");
            }
            else if (age < 12)
            {
                Console.WriteLine("5 GEL");
            }
            else if (age <= 25)
            {
                Console.WriteLine("8 GEL");
            }
            else
            {
                Console.WriteLine("12 GEL");
            }

        }
    }
}
