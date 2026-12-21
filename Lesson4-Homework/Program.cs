namespace Lesson4_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            #region HomeworkN1
            Console.WriteLine("დავალება N1");

            int number;
            Console.WriteLine("შეიყვანეთ რიცხვი: ");
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("გთხოვთ შეიყვანოთ რიცხვი: ");
            }

            for (int i = 1; i <= 10; i++)
            {
                int result = number * i;
                Console.WriteLine(number + " * " + i + " = " + result);
            }

            #endregion


            #region HomeworkN2
            Console.WriteLine("დავალება N2");

            int n;

            Console.WriteLine("შეიყვანეთ რიცხვი: ");
            while (!int.TryParse(Console.ReadLine(), out n) || n < 0)
            {
                Console.Write("გთხოვთ შეიყვანოთ დადებითი რიცხვი: ");
            }

            int sum = 0;
            for (int i = 0; i < n; i += 2)
            {
                sum += i;
            }

            Console.WriteLine("ლუწი რიცხვების ჯამი: " + sum);
            #endregion

            #region HomeworkN3
            Console.WriteLine("დავალება N3");

            Random Num = new Random();
            int sec = Num.Next(1, 101);
            int guess;
            int attempts = 0;

            Console.WriteLine("გამოიცანით რიცხვი 1-დან 100-მდე.");

            do
            {
                Console.WriteLine("შეიყვანეთ რიცხვი: ");
                while (!int.TryParse(Console.ReadLine(), out guess) || guess < 1 || guess > 100)
                {
                    Console.WriteLine("გთხოვთ შეიყვანოთ რიცხვი 1-დან 100-მდე: ");
                }

                attempts++;

                if (guess < sec)
                {
                    Console.WriteLine("ჩაფიქრებული რიცხვი მეტია.");
                }
                else if (guess > sec)
                {
                    Console.WriteLine("ჩაფიქრებული რიცხვი ნაკლებია.");
                }
            } while (guess != sec);

            Console.WriteLine($"გილოცავთ! ჩაფიქრებული რიცხვი \"{sec}\" გამოიცანით {attempts} ცდაში");
            #endregion

        }
    }
}
