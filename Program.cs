using System.ComponentModel.DataAnnotations;
using static Laba3.FilterDelegate;

namespace Laba3
{
    public class FilterDelegate
    {
        public delegate bool FilterCondition(int number);
        public static bool isEven(int number)
        {
            if (number % 2 ==0)
            {
                return true;
            }
            return false;
        }
        public static bool isPositive(int number)
        {
            if (number > 0)
            {
                return true;
            }
            return false;
        }
        public static bool isPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false; 
            }
            return true;
        }
    }
    internal class Program
    {
        public static int Max2(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            return b;
        }
        public static int Min2(int a, int b)
        {
            if (a < b)
            {
                return a;
            }
            return b;
        }
        public static string GetStats(params int[] numbers)
        {
            int length = numbers.Length;
            int summ = 0;
            for (int i = 0; i < length; i++)
            {
                summ += numbers[i];
            }
            double average = summ / length;
            int max = int.MinValue;
            int min = int.MaxValue;
            foreach (int n in numbers)
            {
                if (n > max)
                {
                    max = n;
                }
                if (n < min)
                {
                    min = n;
                }
            }
            return $"\nКол-во: {length};\nСумма: {summ};\nСр. ариф: {average};\nМакс: {max};\nМин: {min};";
        }
        public static string GetStats(params double[] numbers)
        {
            int length = numbers.Length;
            double summ = 0;
            for (int i = 0; i < length; i++)
            {
                summ += numbers[i];
            }
            double average = summ / length;
            double max = double.MinValue;
            double min = double.MaxValue;
            foreach (double n in numbers)
            {
                if (n > max)
                {
                    max = n;
                }
                if (n < min)
                {
                    min = n;
                }
            }
            return $"\nКол-во: {length};\nСумма: {summ};\nСр. ариф: {average};\nМакс: {max};\nМин: {min};";
        }
        public static void Swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }
        public static void ReverseInPlace(int[] array)
        {
            Array.Reverse(array);
        }
        public static int[] ReverseNew(int[] array)
        {
            int[] reversed = new int[array.Length];
            Array.Copy(array, reversed, array.Length);
            Array.Reverse(reversed);
            return reversed;
        }
        public static bool TryFind(int[] array, int value, out int index)
        {
            index = -1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == value)
                {
                    index = i;
                    return true;
                }
            }
            return false;
        }
        public static int[] Filter(int[] sourceArray, FilterCondition condition)
        {
            if (sourceArray == null || condition == null)
                return new int[0];
            List<int> result = new List<int>();
            foreach (int item in sourceArray)
            {
                if (condition(item))
                {
                    result.Add(item);
                }
            }
            return result.ToArray();
        }
        public static void RefSafeAppend(ref int[] sourceArray, int value)
        {
            int[] newArray = new int[sourceArray.Length + 1];
            Array.Copy(sourceArray, newArray, sourceArray.Length);
            newArray[sourceArray.Length] = value;
            sourceArray = newArray;
        }
        public static void BrokenSafeAppend(int[] sourceArray, int value)
        {
            int[] newArray = new int[sourceArray.Length + 1];
            Array.Copy(sourceArray, newArray, sourceArray.Length);
            newArray[sourceArray.Length] = value;
            sourceArray = newArray;
        }
        static void Main(string[] args)
        {
            //Задание 0
            Console.WriteLine($"Max = {Max2(7, -3)}, Min = {Min2(7, -3)}");
            //Задание 1
            Console.WriteLine(GetStats(1, 2, 3));
            Console.WriteLine(GetStats(10, 20, 30, 40, 50));
            Console.WriteLine(GetStats(1.1, 2.2, -5.5));
            Console.WriteLine(GetStats(5.634, 2.24, -0.15, -9.04));
            Console.WriteLine();
            //Задание 2
            //Задача 1
            int a = 14;
            int b = 3904;
            Console.WriteLine($"a = {a}, b = {b}");
            Swap(ref a, ref b);
            Console.WriteLine($"a = {a}, b = {b}");
            Console.WriteLine();
            //Задача 2
            int[] testArray = { 12, 33, -100, 31, -62, 15, -1, 64, -25, 84, 90, 77, -14, -63, -30 };
            Console.WriteLine(string.Join(", ", testArray));
            ReverseInPlace(testArray);
            Console.WriteLine(string.Join(", ", testArray));
            Console.WriteLine();
            //Задача 3
            int[] oldArray = { 90, -4, -74, -28, -91, 25, -17, -31, -5, -43, -20, 96, 97, 35, -85 };
            Console.WriteLine("Старый массив: " + string.Join(", ", oldArray));
            Console.WriteLine("Новый массив: " + string.Join(", ", ReverseNew(oldArray)));
            Console.WriteLine("Старый массив: " + string.Join(", ", oldArray));
            Console.WriteLine();
            //Задание 3
            int[] numbers = { 6, 82, -95, -54, 72, -10, 59 };
            if (TryFind(numbers, 82, out int index))
            {
                Console.WriteLine($"Элемент найден под индексом {index}");
            }
            else
            {
                Console.WriteLine("Элемент не найден");
            }
            if (TryFind(numbers, 54, out index))
            {
                Console.WriteLine($"Элемент найден под индексом {index}");
            }
            else
            {
                Console.WriteLine("Элемент не найден");
            }
            Console.WriteLine();
            //Задание 4
            int[] unfilteredArray = { 175, 980, 828, 782, 654, 678, 6, 922, 87, -47, 854, 229 };
            int[] evenNumbers = Filter(numbers, isEven);
            Console.WriteLine("Чётные числа: " + string.Join(", ", evenNumbers));
            int[] positiveNumbers = Filter(numbers, isPositive);
            Console.WriteLine("Положительные числа: " + string.Join(", ", positiveNumbers));
            int[] primeNumbers = Filter(numbers, isPrime);
            Console.WriteLine("Простые числа: " + string.Join(", ", primeNumbers));
            Console.WriteLine();
            //Задание 5
            int[] array = { 1, 2, 3 };
            Console.WriteLine("--- ЭКСПЕРИМЕНТ 1: Попытка изменить ссылку БЕЗ ref ---");
            Console.WriteLine($"Массив ДО вызова: [{string.Join(", ", array)}]. Хэш-код: {array.GetHashCode()}");
            // Вызываем метод, который должен был бы подменить массив, но не сможет
            BrokenSafeAppend(array, 4);
            Console.WriteLine($"Массив ПОСЛЕ вызова: [{string.Join(", ", array)}]. Хэш-код: {array.GetHashCode()}");
            Console.WriteLine("ОЖИДАНИЕ: Массив должен был измениться. РЕАЛЬНОСТЬ: Он не изменился.\n");

            Console.WriteLine("--- ЭКСПЕРИМЕНТ 2: Изменение ссылки с помощью ref ---");
            Console.WriteLine($"Массив ДО вызова: [{string.Join(", ", array)}]. Хэш-код: {array.GetHashCode()}");
            // А вот этот вызов сработает как надо
            RefSafeAppend(ref array, 4);
            Console.WriteLine($"Массив ПОСЛЕ вызова: [{string.Join(", ", array)}]. Хэш-код: {array.GetHashCode()}");
            Console.WriteLine("ОЖИДАНИЕ: Массив изменился. РЕАЛЬНОСТЬ: Успех!\n");
        }
    }
}