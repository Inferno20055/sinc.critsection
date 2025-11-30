using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using static System.Console;
using System.IO;
namespace sinc.critsection
{
    internal class Program
    {
        /*static List<int> numbers = new List<int>();
        static object lockObject = new object();

        static ManualResetEvent generationCompleted = new ManualResetEvent(false);*/
        
        //задание 2
        static readonly object lockObject = new object();
        static string filePath = "test.txt";
        //задание 3
        static int[] dataArray;
        static void Main(string[] args)
        {
            //задание 1
            /*Thread generatorThread = new Thread(GenerateNumbers);

            Thread thread1 = new Thread(findMax);
            Thread thread2 = new Thread(findMin);
            Thread thread3 = new Thread(findAverage);

            generatorThread.Start();
            thread1.Start();
            thread2.Start();
            thread3.Start();

            generatorThread.Join();
            thread1.Join();
            thread2.Join();
            thread3.Join();

            WriteLine("Работа потоков завершина. Нажмите любую кнопку.");
            ReadKey();*/
            //задание 2
            /*CreateSampleFile();

            Thread countingThread = new Thread(CountSentences);
            Thread modifyThread = new Thread(ModifyFile);

            countingThread.Start();
            modifyThread.Start();

            countingThread.Join();
            modifyThread.Join();

            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();*/
            //задание 3
            Random rand = new Random();
            dataArray = new int[20];
            for (int i = 0; i < dataArray.Length; i++)
            {
                dataArray[i] = rand.Next(1, 101); 
            }

            WriteLine("Исходный массив:");
            PrintArray();

            int searchNumber = rand.Next(1, 101); 
            WriteLine($"\nЧисло для поиска: {searchNumber}\n");

            Thread sortThread = new Thread(SortArray);
            Thread searchThread = new Thread(() => CheckNumberInArray(searchNumber));

            sortThread.Start();
            searchThread.Start();

            sortThread.Join();
            searchThread.Join();

            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();

        }
        //задание 3
        static void PrintArray()
        {
            lock (lockObject)
            {
                foreach (var item in dataArray)
                {
                    Write(item + " ");
                }
                WriteLine();
            }
        }

        static void SortArray()
        {
            lock (lockObject)
            {
                Array.Sort(dataArray);
                WriteLine("Массив отсортирован:");
                PrintArray();
            }
        }

        static void CheckNumberInArray(int number)
        {
            Thread.Sleep(100); 
            lock (lockObject)
            {
                bool found = Array.Exists(dataArray, element => element == number);
                WriteLine($"Число {number} {(found ? "найдено" : "не найдено")} в массиве.");
            }
        }

        //задание 2
        static void CreateSampleFile()
        {
            string[] texts = {
                "Привет! Как дела? Всё хорошо! Отлично.",
                "Это тест. Проверьте работу! Всё работает отлично?",
                "Заменять ! на # очень интересно! Проверим!"
            };

            Random rand = new Random();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                sb.AppendLine(texts[rand.Next(texts.Length)]);
            }

            File.WriteAllText(filePath, sb.ToString());
            WriteLine($"Файл {filePath} создан и заполнен случайным текстом.");
        }

        static void CountSentences()
        {
            lock (lockObject)
            {
                string content = File.ReadAllText(filePath);
                int count = 0;
                foreach (char c in content)
                {
                    if (c == '.' || c == '?' || c == '!')
                        count++;
                }
                WriteLine($"Количество предложений: {count}");
            }
        }

        static void ModifyFile()
        {
            Thread.Sleep(500); 
            lock (lockObject)
            {
                string content = File.ReadAllText(filePath);

                string modifiedContent = content.Replace('!', '#');
                File.WriteAllText(filePath, modifiedContent);
                WriteLine("Файл модифицирован: все '!' заменены на '#'.");
            }
        }
        /*static void GenerateNumbers() {
            Random rand = new Random();
            lock (lockObject) 
            {
                for (int i = 0; i < 1000; i++)
                {
                    int num = rand.Next(0, 5001);
                    numbers.Add(num);
                }
            }
            WriteLine("Генерация завершена.");
            generationCompleted.Set();
        }
        static void findMax() {
            generationCompleted.WaitOne();
            int max;
            lock (lockObject)
            {
                max = int.MinValue;
                foreach (var num in numbers)
                {
                    if (num > max) max = num;
                }
            }
            WriteLine($"Максимальное число: {max}");
        }
        static void findMin() {
            generationCompleted.WaitOne();
            int max;
            lock (lockObject)
            {
                max = int.MinValue;
                foreach (var num in numbers)
                {
                    if (num < max) max = num;
                }
            }
            WriteLine($"Минимальное число: {max}");
        }
        static void findAverage() {
            generationCompleted.WaitOne();
            double average;
            lock (lockObject)
            {
                long sum = 0;
                foreach (var num in numbers)
                {
                    sum += num;
                }
                average = (double)sum / numbers.Count;
            }
            WriteLine($"Среднее арифметическое: {average:F2}");
        }*/

    }
}
