using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTVN
{
    internal class Program
    {
        public static void Bai1()
        {
            int a, b, c;
            Console.WriteLine("Nhap canh thu nhat: ");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap canh thu hai: ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap canh thu ba: ");
            c = int.Parse(Console.ReadLine());
            if (a + b <= c || b + c <= a || c + a <= b)
                Console.WriteLine("Khong the tao duoc tam giac");
            if (a == b && b == c)
                Console.WriteLine("Tam giac deu");
            else if (a == b || b == c || c == a)
                Console.WriteLine("Tam giac can");
            else Console.WriteLine("Tam giac thuong");

        }

        public static void Bai2()
        {
            Console.WriteLine("Enter your select(1. Circle, 2.Square, 3.Triangle): ");
            int choose = int.Parse(Console.ReadLine());
            switch (choose)
            {
                case 1:
                    Console.WriteLine("Enter r: ");
                    float r = float.Parse(Console.ReadLine());
                    Console.WriteLine("Result: " + r * r * Math.PI); 
                    break;
                case 2: 
                    Console.WriteLine("Enter length: ");
                    float a = float.Parse(Console.ReadLine());
                    Console.WriteLine("Enter width: ");
                    float b = float.Parse(Console.ReadLine());
                    Console.WriteLine("Result: " + a * b);
                    break;
                case 3:
                    Console.WriteLine("Enter the length of one side: ");
                    float d = float.Parse(Console.ReadLine());
                    Console.WriteLine("Enter height: ");
                    float h = float.Parse(Console.ReadLine());
                    Console.WriteLine("Result: " + h * d/2);
                    break;
                default:
                    Console.WriteLine("Nhap tu 1 den 3");
                    break;
            }
        }

        public static void Bai3()
        {
            Console.WriteLine("Enter row of triangle: ");
            int row = int.Parse(Console.ReadLine());
            for (int i = 0; i < row; i++)
            {
                for (int a = 1; a < row - i; a++)
                {
                    Console.Write(" ");
                }
                int j = 1;
                while(j<i+1)
                {
                    Console.Write(j);
                    j++;
                }
                while (j > 0)
                {
                    Console.Write(j);
                    j--;
                }
                Console.WriteLine();
            }
        }

        public static void Bai4()
        {
            Console.WriteLine("Enter original string: ");
            string a = Console.ReadLine();
            Console.WriteLine("Enter string to find: ");
            string b = Console.ReadLine();
            int position = a.IndexOf(b);
            if (position == -1)
            {
                Console.WriteLine(b + " is not exist in original string");
                return;
            }
            Console.WriteLine("Enter string to insert: ");
            string c = Console.ReadLine();
            a = a.Insert(position, c);
            Console.WriteLine("Result: " + a);
        }

        public static void Bai5()
        {
            float total = 0;
            float max = 0;
            float min = 10000000;
            int count = 0;
            int A = 0;
            int B = 0;
            int C = 0;
            int D = 0;
            Console.WriteLine("Enter number of studen in class: ");
            int nums = int.Parse(Console.ReadLine());
            float[] arr = new float[nums];
            for(int i = 0;i<nums;i++)
            {
                Console.WriteLine("Enter mark for student [" + i + "]: "); 
                arr[i] = float.Parse(Console.ReadLine());
            }   
            foreach(float i in arr)
            {
                total += i;
                if (i > max)
                    max = i;
                if(i < min)
                    min = i;
                if (i >= 5)
                    count++;
                if (i < 5)
                    D++;
                else if (i < 6.5)
                    C++;
                else if (i < 8)
                    B++;
                else
                    A++;
            }
            Console.WriteLine("Average Mark: " + total / nums);
            Console.WriteLine("Max Mark: " + max);
            Console.WriteLine("Min Mark: " + min);
            Console.WriteLine("Number student pass: " + count);
            Console.WriteLine("Classification: ");
            Console.WriteLine("Excellent: " + A); 
            Console.WriteLine("Good: " + B);
            Console.WriteLine("Average: " + C);
            Console.WriteLine("Weak: " + D);
        }

        static void Main(string[] args)
        {
            int choose = -1;
            while (choose !=6) 
            {
                Console.WriteLine("================CHECK HOMEWORK=============");
                Console.WriteLine("1.Exercise 1: ");
                Console.WriteLine("2.Exercise 2: ");
                Console.WriteLine("3.Exercise 3: ");
                Console.WriteLine("4.Exercise 4: ");
                Console.WriteLine("5.Exercise 5: ");
                Console.WriteLine("6. Exit ");
                Console.WriteLine("Enter number of Exercise: (1-6)");
                choose = int.Parse(Console.ReadLine());
                switch (choose)
                {
                    case 1:
                        Bai1();
                        break;
                    case 2:
                        Bai2();
                        break;
                    case 3:
                        Bai3();
                        break;
                    case 4:
                        Bai4();
                        break;
                    case 5:
                        Bai5();
                        break;
                    case 6:
                        Console.WriteLine("Exit program ...");
                        break;
                    default:
                        Console.WriteLine("Choose a number from 1-6");
                        break;
                }
            }
        }
    }
}
