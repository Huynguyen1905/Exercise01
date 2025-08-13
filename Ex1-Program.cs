using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace Exercise1_Huy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ex01();
            Ex02(); 
            Ex03();
            Ex04();
            Ex05();
            Ex06();
            Ex07();
            Ex08();
            Ex09();
            Ex10();
        }
        static void Ex01()
        {// Tính tổng của a và b
            Console.WriteLine("-Tính tổng-");
            Console.WriteLine("Enter a:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter b:");
            int b = Convert.ToInt32(Console.ReadLine());
            int Sumtotal = a + b;
            Console.WriteLine($"Sum of a and b is:  ={Sumtotal}");

        }
        static void Ex02()
        {// Đổi giá trị của a và b
            Console.WriteLine("-Đổi giá trị-");
            Console.WriteLine("Enter a:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter b:");
            int b = Convert.ToInt32(Console.ReadLine());
            int swap = a;
            a = b;
            b = swap;
            Console.WriteLine($"Values after swapping are:a ={a},b={b}");
        }
        static void Ex03()
        {// Nhân a và b
            Console.WriteLine("-Tính tích-");
            Console.WriteLine("Enter a:");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter b:");
            double b = Convert.ToDouble(Console.ReadLine());
            double multiplied = a * b;
            Console.WriteLine($"a*b={multiplied}");
        }
        static void Ex04()
        {// Chuyển đổi feet sang mét
            Console.WriteLine("-Đổi đơn vị-");
            Console.WriteLine("Enter a:");
            double a = Convert.ToDouble(Console.ReadLine());
            double b = a * 0.3048;
            Console.WriteLine($"a in meters is: {b} m");
        }
        static void Ex05()
        {// Chuyển đổi giữa độ F và độ C
            Console.WriteLine("-Đổi độ-");
            Console.WriteLine("1.F to C");
            Console.WriteLine("2.C to F");
            Console.Write("Convert (1 or 2):");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                Console.Write("Enter temperature in Fahrenheit: ");
                double fahrenheit = Convert.ToDouble(Console.ReadLine());
                double celsius = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"Temperature in Celsius: {celsius}");
            }
            else if (choice == 2)
            {
                Console.Write("Enter temperature in Celsius: ");
                double celsius = Convert.ToDouble(Console.ReadLine());
                double fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine($"Temperature in Fahrenheit: {fahrenheit}");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");


            }

        }
        static void Ex06()
        {// Hiển thị kích thước của các kiểu dữ liệu trong C#
            Console.WriteLine("=== Size of Data Types in C# ===");
            Console.ReadKey();
            Console.WriteLine($"Size of bool: {sizeof(bool)} bytes");
            Console.WriteLine($"Size of char: {sizeof(char)} bytes");
            Console.WriteLine($"Size of byte: {sizeof(byte)} bytes");
            Console.WriteLine($"Size of sbyte: {sizeof(sbyte)} bytes");
            Console.WriteLine($"Size of short: {sizeof(short)} bytes");
            Console.WriteLine($"Size of ushort: {sizeof(ushort)} bytes");
            Console.WriteLine($"Size of int: {sizeof(int)} bytes");
            Console.WriteLine($"Size of uint: {sizeof(uint)} bytes");
            Console.WriteLine($"Size of long: {sizeof(long)} bytes");
            Console.WriteLine($"Size of ulong: {sizeof(ulong)} bytes");
            Console.WriteLine($"Size of float: {sizeof(float)} bytes");
            Console.WriteLine($"Size of double: {sizeof(double)} bytes");
            Console.WriteLine($"Size of decimal: {sizeof(decimal)} bytes");

        }
        static void Ex07()
        {// Hiển thị giá trị ASCII của một ký tự
            Console.WriteLine("-Giá trị ASCII-");
            char a;
            Console.WriteLine("Enter a character:");
            a = Console.ReadKey().KeyChar;
            int asciiValue = (int)a;
            Console.WriteLine($"/nThe ASCII value of '{a}' is: {asciiValue}");
        }
        static void Ex08()
        {// Tính diện tích hình tròn
            Console.WriteLine("Diện tích hình tròn");
            Console.WriteLine("Enter r:");
            double r = Convert.ToDouble(Console.ReadLine());
            double area = Math.PI * r * r;
            Console.WriteLine($"Area of circle is: {area}");
        }
        static void Ex09()
        {// Tính diện tích hình vuông
            Console.WriteLine("Diện tích hình vuông");
            Console.WriteLine("Enter r:");
            double r = Convert.ToDouble(Console.ReadLine());
            double area = r * r;
            Console.WriteLine($"Area of square is: {area}");

        }
        static void Ex10()
        {// Chuyển đổi ngày sang năm, tuần và ngày
            Console.WriteLine("Đổi ngày sang năm, tuần, ngày");
            Console.WriteLine("Enter days:");
            int days = Convert.ToInt32(Console.ReadLine());
            if (days < 0)
            {
                Console.WriteLine("Invalid input. Days cannot be negative.");
            }
            else
            {
                int years = days / 365;
                int remainingDays = days % 365;
                int weeks = remainingDays / 7;
                remainingDays = remainingDays % 30;
                Console.WriteLine($"{days} days is approximately {years} years, {weeks} weeks, and {remainingDays} days.");
            }
        }

    }
}


    