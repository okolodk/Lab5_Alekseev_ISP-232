using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab5_Alekseev_ISP_232
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 2
            //string name = Console.ReadLine();
            //GreetUser(name);

            //Задание 2
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //int num2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"{num1} + {num2} = {AddNumbers(num1, num2)}");

            //Задание 3
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(IsEven(num1));

            //Задание 4
            //int[] arr = { 31, 12, 3, 44, 415, 65, 73 };
            //Console.WriteLine(FindMax(arr));

            //Задание 5
            //double celsius = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine(ConvertCelsiusToFahrenheit(celsius));

            //Задание 6
            //Console.WriteLine(CountVowels(Console.ReadLine()));

            //Задание 7
            //Console.WriteLine(GeneratePassword(Convert.ToInt32(Console.ReadLine())));

            //Задание 8
            //Console.WriteLine(IsPalindrome(Console.ReadLine()));

            //Задание 9
            //int[] arr = {1, 2, 3, 4, 5, 6};
            //arr = ReverseArray(arr);
            //for(int i = 0; i < arr.Length; i++) { Console.Write(arr[i] + " "); }

            //Задание 10
            //string[] operation = { "Сложение", "Вычитание", "Умножение", "Деление" };
            //for (int i = 0; i < operation.Length; i++)
            //{
            //    Console.WriteLine(operation[i]);
            //}
            //string option = Console.ReadLine();
            //switch (option)
            //{
            //    case "Сложение":
            //        double x_sum = double.Parse(Console.ReadLine());
            //        double y_sum = double.Parse(Console.ReadLine());
            //        Console.WriteLine(sum(x_sum, y_sum));
            //        break;
            //    case "Вычитание":
            //        double x_dif = double.Parse(Console.ReadLine());
            //        double y_dif = double.Parse(Console.ReadLine());
            //        Console.WriteLine(dif(x_dif, y_dif));
            //        break;
            //    case "Умножение":
            //        double x_mul = double.Parse(Console.ReadLine());
            //        double y_mul = double.Parse(Console.ReadLine());
            //        Console.WriteLine(mul(x_mul, y_mul));
            //        break;
            //    case "Деление":
            //        double x_div = double.Parse(Console.ReadLine());
            //        double y_div = double.Parse(Console.ReadLine());
            //        Console.WriteLine(div(x_div, y_div));
            //        break;
            //}

            //Задание 11.1
            //Console.WriteLine(IsPrime(Convert.ToInt32(Console.ReadLine())));
            //Задание 11.2
            //Console.WriteLine(PrintPrimesUpTo(Convert.ToInt32(Console.ReadLine())));
        }
        //Задание 1
        //static void GreetUser(string name) { Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!"); }

        //Задание 2
        //static int AddNumbers(int num1, int num2) { return num1 + num2; }

        //Задание 3
        //static bool IsEven(int num) { return num % 2 == 0;}

        //Задание 4
        //static int FindMax(int[] arr) {
        //    int max_el = -1000;
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (arr[i] > max_el) { max_el = arr[i]; }              
        //    }
        //    return max_el;
        //}

        //Задание 5
        //static double ConvertCelsiusToFahrenheit(double celsius) { return celsius * 9 / 5 + 32; }

        //Задание 6
        //static int CountVowels(string str)
        //{
        //    int count_result = 0;
        //    for (int i = 0; i < str.Length; i++)
        //    {
        //        if ("aieuo".Contains(str[i])) {
        //            count_result++;
        //        }

        //    }
        //    return count_result;
        //}

        //Задание 7
        //static string GeneratePassword(int length)
        //{
        //    Random  random = new Random();
        //    string password = "";
        //    int[] numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        //    string[] alphabet = {
        //        "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
        //        "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"};

        //    for (int i = 0; i < length; i++)
        //    {
        //        int r = random.Next(1, 10);
        //        Console.WriteLine(r);
        //        if (r >= 1 && r <=4 )
        //        {
        //            int num_r = random.Next(0, numbers.Length);
        //            password += numbers[num_r];
        //        }
        //        else
        //        {
        //            int alf_r = random.Next(0, alphabet.Length);
        //            password += alphabet[alf_r];

        //        }

        //    }
        //    return password;
        //}

        //Задание 8
        //static bool IsPalindrome(string palindrome) {
        //    bool result = true;
        //    int center = palindrome.Length/2;
        //    for (int i = 0; i < center; i++) {
        //        if (palindrome[i] != palindrome[palindrome.Length-i-1]) {
        //            result = false; break;
        //        }
        //    }
        //    return result;

        //}
        //Задание 9
        //static int[] ReverseArray(int[] array) 
        //{
        //    int center = array.Length / 2;
        //    for (int i = 0; i < center; i++) { 
        //        int el = array[i];
        //        array[i] = array[array.Length - i - 1];
        //        array[array.Length - i - 1] = el;
        //    }
        //    return array; 
        //}
        //Задание 10

        //static double sum(double x, double y) { return x + y; }
        //static double dif(double x, double y) { return x - y; }
        //static double mul(double x, double y) { return x * y; }
        //static double div(double x, double y) { return x / y; }

        //Задание 11.1
        //static bool IsPrime(int number)
        //{
        //    bool result = true;
        //    for (int i = 2; i < number; i++)
        //    {
        //        if (number % i == 0) { result = false; break; }
        //    }
        //    return result;
        //}
        //Задание 11.2
        //static string PrintPrimesUpTo(int n)
        //{
        //    string result = "";
        //    for (int i = 2; i < n; i++)
        //    {
        //        int count = 0;
        //        for (int j = 2; j < i; j++)
        //        {
        //            if (i % j == 0) { count++; }
        //        }
        //        if (count == 0)
        //        {
        //            result += i + "; ";
        //        }
        //    }
        //    return result;
        //}
    }
}
