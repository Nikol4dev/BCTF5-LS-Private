namespace Lesson6_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region HomeworkN1

            /* მომხმარებელს შეჰყავს სტუდენტის სამი გამოცდის ქულა (0-დან 100-მდე).
            დაწერეთ მეთოდები:
            · CalculateAverage — საშუალო ქულის გამოთვლა.
            · GetGrade — ქულის მიხედვით შეფასების დაბრუნება.
            · IsPassed — განსაზღვრა, ჩააბარა თუ არა სტუდენტმა.
            · IsValidScore — ლოკალური ფუნქცია, რომელიც ამოწმებს, ქულა დასაშვებ დიაპაზონშია თუ არა.
            დამატებითი პირობა: პროგრამამ დაბეჭდოს საშუალო ქულა, შეფასება და ჩაბარების სტატუსი.*/

            int[] scores = new int[3];

            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write("Enter score " + (i + 1) + " (0-100): ");
                scores[i] = int.Parse(Console.ReadLine());

                while (!IsValidScore(scores[i]))
                {
                    Console.Write("Wrong score! Enter a number from 0 to 100: ");
                    scores[i] = int.Parse(Console.ReadLine());
                }
            }

            double average = CalculateAverage(scores);
            Console.WriteLine("Average: " + average);
            Console.WriteLine("Grade: " + GetGrade(average));

            if (IsPassed(average))
            {
                Console.WriteLine("Status: Passed");
            }
            else
            {
                Console.WriteLine("Status: Failed");
            }

            bool IsValidScore(int score)
            {
                return score >= 0 && score <= 100;
            }

            #endregion


            #region HomeworkN2


            /* მომხმარებელს შეჰყავს ერთი მთელი რიცხვი. პროგრამამ უნდა გააანალიზოს ის.
            დაწერეთ მეთოდები:
            · IsEven — ლუწია თუ კენტი.
            · IsPrime — მარტივია თუ არა.
            · CountDigits — რამდენი ციფრისგან შედგება.
            · ReverseNumber — რიცხვის ციფრების შებრუნება.
            · ლოკალური ფუნქცია IsPositive — დადებითობის შემოწმება.
            დამატებითი პირობა: ყველა შედეგი ცალკე ხაზზე გამოიტანეთ. რიცხვის შებრუნებისას გაითვალისწინეთ ნულიც. */

            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            if (IsEven(number))
            {
                Console.WriteLine("number is even");
            }
            else
            {
                Console.WriteLine("number is odd");
            }

            if (IsPrime(number))
            {
                Console.WriteLine("It is a prime number");
            }
            else
            {
                Console.WriteLine("It is not a prime number");
            }

            Console.WriteLine("number of digits: " + CountDigits(number));
            Console.WriteLine("reversed number: " + ReverseNumber(number));

            if (IsPositive(number))
            {
                Console.WriteLine("number is positive");
            }
            else if (number == 0)
            {
                Console.WriteLine("number is zero");
            }
            else
            {
                Console.WriteLine("number is negative");
            }

            bool IsPositive(int n)
            {
                return n > 0;
            }

            #endregion
        }

        #region MethodsN1

        static double CalculateAverage(int[] scores)
        {
            double sum = 0;

            for (int i = 0; i < scores.Length; i++)
            {
                sum += scores[i];
            }

            return sum / scores.Length;
        }

        static string GetGrade(double score)
        {
            if (score >= 91) return "A";
            if (score >= 81) return "B";
            if (score >= 71) return "C";
            if (score >= 61) return "D";
            if (score >= 51) return "E";
            return "F";
        }

        static bool IsPassed(double score)
        {
            return score >= 51;
        }
        #endregion

        #region MethodsN2

        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        static bool IsPrime(int number)
        {
            if(number < 2)
            {
                return false;
            }

            for (int i = 2; i <= number / i; i++)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static int CountDigits(int number)
        {
            int count = 0;
            do
            {
                count++;
                number /= 10;
            } while (number != 0);
            return count;
        }

        static long ReverseNumber(int number)
        {
            long reversed = 0;
            while(number != 0)
            {
                int lastDigit = number % 10;
                reversed = reversed * 10 + lastDigit;
                number /= 10;
            }
            return reversed;
        }
        #endregion
    }
}
