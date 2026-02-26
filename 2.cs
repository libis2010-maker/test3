using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class Program
    {
        static void ARe()
        {
            int[] arr = { 34, 67, 34, 12, 26, 51 };
            int digit = 2;
            int counter = 0, max = 0;
            for (int i = 0; i < arr.Length; i++)
            {

                if (arr[i] % 10 == digit || arr[i] / 10 == digit)
                {
                    counter++;
                    if (max < arr[i])
                        max = arr[i];
                }
            }
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 10 == i)
                    Console.WriteLine(i + " ");
            }
            Console.WriteLine(max);
            Console.WriteLine(counter);
        }
        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                Console.WriteLine(arr[i] + " ");
            Console.WriteLine();

        }
        static void Lo3()
        {
            int[] arr = new int[8];
            int[] arr2 = new int[8];
            int[] arr3 = new int[8];
            int total = 0;
            double grade = 0;
            for (int i = 0; i < 8; i++) {
                Console.WriteLine("int your grade");
                arr[i] = int.Parse(Console.ReadLine());
                total += arr[i];
            }
            Console.WriteLine("arg:" + total / (double)arr.Length);
            for (int i = 0; i < 8; i++)
            {
                if (arr[i] > grade)
                    arr2[i] = arr[i];
            }
            for (int i = 0; i < 8; i++)
            {
                if (arr[i] <= 60)
                    arr3[i] = arr[i];
            }
            for (int i = 0; i < 8; i++)
            {
                if (arr[i] >= 90)
                    Console.WriteLine("הצטיינות יתרה");
            }
            PrintArray(arr);
            PrintArray(arr2);
            PrintArray(arr3);

        }
        static void Ordefood()
        {
            string[] arr = { "pizza", "pasta", "salat" };
            int[] arr2 = new int[3];
            int numoffood = 0, whatfood = 0, maxfoodnum = 0, minfoodnum = 0;
            string maxfood = "", minfood = "";
            while (true)
            {

                Console.WriteLine("int num of food you want");
                whatfood = int.Parse(Console.ReadLine());
                if (whatfood == 0) break;
                Console.WriteLine("how mach food?");
                numoffood = int.Parse(Console.ReadLine());
                arr2[whatfood - 1] += numoffood;
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                if (arr2[i] > maxfoodnum)
                {
                    maxfoodnum = arr2[i];
                    maxfood = arr[i];
                    if (arr2[i] < minfoodnum)
                    {
                        minfoodnum = arr2[i];
                        minfood = arr[i];
                    }
                }
            }
                PrintArray(arr2);
                Console.WriteLine("max:" + maxfood + "(" + maxfoodnum + ")");
                Console.WriteLine("max:" + minfood + "(" + minfoodnum + ")");

            }
        static void Task6num()
        {
            int[] arr = new int[100];
            int [] arr2 = new int[70];
            Random rnd = new Random();
            int maxnum1=0, maxnum2=0, max1index=0, max2index=0;
            for (int i = 0; i < arr.Length; i++) {
                arr[i] = rnd.Next(25, 96);
                arr2[i] = arr[i - 25];
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                if (arr2[i] > maxnum1) { 
                    maxnum2 = maxnum1;
                    max1index = i; max2index = max1index;
                    maxnum1 = arr2[i];}
                else if (arr2[i]>maxnum2)
                    maxnum2 = arr2[i];
                    
            }
            PrintArray(arr);
            PrintArray (arr2);
            Console.WriteLine("max1"+max1index+25);
            Console.WriteLine("max2" + max2index + 25);

        }
        public static int Exact(string[] arr,int num)
        {
            
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Length == num)
                    count++;
            }
            return count;

        }
        public static void Small(int[] arr)
        {
            int num = 25,countnum=0;
            for (int i = 0;i < arr.Length; i++)
            {
                if (arr[i] < num)
                    countnum += arr[i];
            }
            Console.WriteLine(countnum);
        }
        static void Po()
            {
                char[] arr = { 'a', 'b', 'w', 'r', 'i', 'j' };
                int counter = 0;
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    if (arr[i + 1] - arr[i] == 1)
                        counter++;
                }
                Console.WriteLine(counter);
            }
        static void Jo()
            {
                int[] arr = new int[15];
                int[] arr2 = new int[15];
                Random rnd = new Random();
                for (int i = 0; i < arr.Length; i++)
                {
                    int digit = rnd.Next(0, 6);
                    arr[i] = digit;
                }

                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] !=0)
                        arr2[i] = arr[i];
                }
                Console.WriteLine(arr);
                Console.WriteLine(arr2);
            }
        static void Main(string[] args)
            {
            int[] arr = { 24, 21, 12, 14, 67, 89, 56, 55, 23 };
            Small(arr);
                
            }
        }
    }
