using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lr5
{
    class Program
    {
        static void Main(string[] args)
        {
            
                int K = 25;
                int N = (int)Math.Floor(20 + 0.6 * K);
                Console.WriteLine($" варiант 25. K={K}, N={N} ");
                Console.WriteLine();

                int[] array = GenerateRandomArray(N, 10, 100);
                Console.WriteLine("Початковий (несортований) масив:");
                PrintArray(array);

                int[] unsortedArray = (int[])array.Clone();

                Console.WriteLine("Запускаємо сортування вставками (Insertion Sort)...");

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                InsertionSort(array);

                stopwatch.Stop();
                Console.WriteLine($"Сортування завершено. Час виконання: {stopwatch.Elapsed.TotalMilliseconds} мс");

                Console.WriteLine("\nВiдсортований масив:");
                PrintArray(array);

                Console.WriteLine("Введiть ключове значення (число вiд 10 до 100) для пошуку:");
                int keyToSearch = int.Parse(Console.ReadLine());

                Console.WriteLine("\n Результати бiнарного пошуку (завдання 5) ");
                int indexBinary = BinarySearch(array, keyToSearch);

                if (indexBinary != -1)
                {
                    Console.WriteLine($"-> (Бiнарний) Елемент {keyToSearch} знайдено в масивi на позицiї {indexBinary}.");
                }
                else
                {
                    Console.WriteLine($"-> (Бiнарний) Елемент {keyToSearch} в масивi НЕ знайдено.");
                }

                int count = CountOccurrences(array, keyToSearch);
                Console.WriteLine($"\n Результати пiдрахунку (завдання 4) ");
                Console.WriteLine($"-> Елемент {keyToSearch} зустрiчається в масивi {count} раз(iв).");

                Console.WriteLine("\n Результати послiдовного пошуку (завдання 6) ");
                int indexSequential = SequentialSearch(unsortedArray, keyToSearch);

                if (indexSequential != -1)
                {
                    Console.WriteLine($"-> (Послiдовний) Елемент {keyToSearch} знайдено в масивi на позицiї {indexSequential}.");
                }
                else
                {
                    Console.WriteLine($"-> (Послiдовний) Елемент {keyToSearch} в масивi НЕ знайдено.");
                }
            }

            public static int[] GenerateRandomArray(int size, int min, int max)
            {
                int[] array = new int[size];
                Random rand = new Random();
                for (int i = 0; i < size; i++)
                {
                    array[i] = rand.Next(min, max + 1);
                }
                return array;
            }

            public static void PrintArray(int[] array)
            {
                Console.WriteLine("[" + string.Join(", ", array) + "]");
                Console.WriteLine();
            }

            public static void InsertionSort(int[] array)
            {
                for (int i = 1; i < array.Length; i++)
                {
                    int key = array[i];
                    int j = i - 1;

                    while (j >= 0 && array[j] > key)
                    {
                        array[j + 1] = array[j];
                        j = j - 1;
                    }
                    array[j + 1] = key;
                }
            }

            public static int BinarySearch(int[] array, int key)
            {
                int left = 0;
                int right = array.Length - 1;

                while (left <= right)
                {
                    int mid = left + (right - left) / 2;

                    if (array[mid] == key)
                    {
                        return mid;
                    }

                    if (array[mid] < key)
                    {
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid - 1;
                    }
                }
                return -1;
            }

            public static int CountOccurrences(int[] array, int key)
            {
                int count = 0;
                foreach (int val in array)
                {
                    if (val == key)
                    {
                        count++;
                    }
                }
                return count;
            }

            public static int SequentialSearch(int[] array, int key)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] == key)
                    {
                        return i;
                    }
                }
                return -1;
            }
        }
    }

