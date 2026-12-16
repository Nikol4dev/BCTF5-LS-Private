namespace Lesson3_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("დავალება N1");
            #region HomeworkN1
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("შეიყვანეთ ასაკი: ");
            int age;

            if ((!int.TryParse(Console.ReadLine(), out age)) || age < 0)
            {
                Console.WriteLine("არასწორი ასაკი.");
            } 
            else if( age >= 18)
            {
                Console.WriteLine("გილოცავ! ხმის მიცემის უფლება გაქვთ.");
            }
            else
            {
                Console.WriteLine("სამწუხაროდ ხმის მიცემის უფლება ჯერ არ გაქვთ.");
            }

            #endregion
            Console.WriteLine("დავალება N2");
            #region HomeworkN2
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("შეიყვანეთ პირველი რიცხვი: ");
            int a = int.Parse(Console.ReadLine());
            
            Console.WriteLine("შეიყვანეთ მე-2 რიცხვი: ");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("შეიყვანეთ მე-3 რიცხვი: ");
            int c = int.Parse(Console.ReadLine());

            int max = a;
            int position = 1;

            if (b > max)
            {
                max = b;
                position = 2;
            }
            if (c > max)
            {
                max = c;
                position = 3;
            }
            switch (position)
            {
                case 1:
                    Console.WriteLine("პირველი რიცხვი მაქსიმალურია წარმოდგენილ რიცხვებს შორის.");
                    break;
                case 2:
                    Console.WriteLine("მე-2 რიცხვი მაქსიმალურია წარმოდგენილ რიცხვებს შორის.");
                    break;
                case 3:
                    Console.WriteLine("მე-3 რიცხვი მაქსიმალურია წარმოდგენილ რიცხვებს შორის.");
                    break ;
            }


            #endregion
            Console.WriteLine("დავალება N3");
            #region HomeworkN3
            Console.OutputEncoding= System.Text.Encoding.UTF8;

            Console.WriteLine("შეიყვანეთ პირველი რიცხვი: ");
            int x;
            if (!int.TryParse(Console.ReadLine(), out x))
            {
                Console.WriteLine("გთხოვთ შეიყვანოთ რიცხვი.");
                return;
            }

            Console.WriteLine("შეიყვანეთ მეორე რიცხვი: ");
            int y;
            if(!int.TryParse(Console.ReadLine(), out y))
            {
                Console.WriteLine("გთხოვთ შეიყვანოთ რიცხვი.");
                return;
            }

            int sum = (x == y) ? (x + y) * 3 : x + y;
            Console.WriteLine(sum);

            #endregion
        }
    }
}
