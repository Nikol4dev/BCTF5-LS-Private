namespace Lesson5_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region HomeworkN1
            int[] firstArray = { 1, 2, 3 };
            int[] secondArray = { 4, 5, 6 };

            int[] resultArray = new int[firstArray.Length + secondArray.Length];

            for (int i = 0; i < resultArray.Length; i++)
            {
                if (i < firstArray.Length)
                {
                    resultArray[i] = firstArray[i];
                }
                else
                {
                    resultArray[i] = secondArray[i - firstArray.Length];
                }
            }

            Console.Write("resultArray = [");

            for (int i = 0; i < resultArray.Length; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write(resultArray[i]);
            }
            Console.WriteLine("]");

            #endregion


            #region HomeworkN2

            int[] array = { 3, 5, -4, 8, 11, 1, -1, 6 };
            Console.Write("targetSum= ");
            int targetSum = int.Parse(Console.ReadLine());

            int pairCount = 0;

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] + array[j] == targetSum)
                    {
                        pairCount++;
                    }
                }
            }

            int[,] pairsArray = new int[pairCount, 2];

            int row = 0;

            for (int i = array.Length - 1; i >= 0; i--)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] + array[j] == targetSum)
                    {
                        pairsArray[row, 0] = array[i];
                        pairsArray[row, 1] = array[j];
                        row++;
                    }
                }
            }


            if (pairCount == 0)
            {
                Console.WriteLine("No pairs found.");
            }
            else
            {
                Console.Write("resultArray = [ ");
                for (int i = 0; i < pairCount; i++)
                {
                    if (i > 0)
                    {
                        Console.Write(", ");
                    }
                    Console.Write("[" + pairsArray[i, 0] + ", " + pairsArray[i, 1] + "]");
                }
                Console.Write(" ]");
            }

            Console.ReadKey();
            #endregion

        }
    }
}
