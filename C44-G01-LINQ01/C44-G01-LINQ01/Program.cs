using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Threading;
using System.Xml.Linq;
using static C44_G01_LINQ01.ListGenerators;



namespace C44_G01_LINQ01
{
    public class Program
    {
        static void Main(string[] args)
        {
            
            ////////////////////////////////////////////////////////////////
            #region LINQ - Restriction Operators
            #region Num 1
            Console.WriteLine("SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS  LINQ - Restriction Operators SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS");
            //1-1. Find all products that are out of stock.
            //USing Fluient
            Console.WriteLine("\n ***************Q_Num 1 *********************");
            var Result1 = ProductList.Where(p => p.UnitsInStock == 0);
            foreach (var Unit in Result1)
            {
                Console.WriteLine(Unit);
            }
            //Using Query 
            //var Result1Q = from P in ProductList
            //               where P.UnitsInStock == 0
            //               select P;
            //foreach (var Unit in Result1Q)

            //{
            //    Console.WriteLine(Unit);
            //}
            ///************************* 
            #endregion
            #region  Num 2
            Console.WriteLine("\n**************Q_Num 2 **********************");
            //2. Find all products that are in stock and cost more than 3.00 per unit.
            Result1 = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            foreach (var Unit in Result1)
            {
                Console.WriteLine(Unit);
            }
            #endregion
            #region Num 3
            //3. Returns digits whose name is shorter than their value.
            // String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            Console.WriteLine("\n**************Q_Num 3 **********************");
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            int i = 0;
            foreach (var Unit in Arr)
            {
                if (Unit.Length < i)
                {
                    Console.WriteLine(Unit);
                }
                i++;
            }
            #endregion
            #endregion

            /////SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS

            #region LINQ - Element Operators
            Console.WriteLine("\nSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS   LINQ - Element Operators SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS");
            //1. Get first Product out of Stock 
            Console.WriteLine("\n**************Q_Num 1 **********************");
            var Result2 = ProductList.First(p => p.UnitsInStock == 0);
            Console.WriteLine(Result2);

            //2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            Console.WriteLine("\n**************Q_Num 2 **********************");
            var Result3 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(Result3);

            //3. Retrieve the second number greater than 5 

            Console.WriteLine("\n**************Q_Num 3 **********************");
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            List<int> list_temp = new List<int>();
            for (int j = 0; j < Arr3.Length; j++)
            {
                if (Arr3[j] > 5)
                {
                    list_temp.Add(Arr3[j]);
                }
            }
            int[] arr_temp = list_temp.OrderBy(ar => ar).ToArray();
            Console.WriteLine(arr_temp[1]);
            #endregion

            /////SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS
            #region LINQ - Aggregate Operators
            Console.WriteLine("\nSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS   LINQ - Aggregate Operators SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS");

            //1  1.Uses Count to get the number of odd numbers in the array
            Console.WriteLine("\n**************Q_Num 1 **********************");
            int[] Arr4 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result4 = Arr4.Where(ar => (ar % 2) == 1);
            foreach (int ar in result4) { Console.WriteLine(ar); }

            Console.WriteLine("\n**************Q_Num 2 **********************");
            //2. Return a list of customers and how many orders each has.

            int result5 = CustomerList.SelectMany(c => c.Orders).Count();
            Console.WriteLine(result5);


            Console.WriteLine("\n**************Q_Num 3 **********************");
            //3.Return a list of categories and how many products each has
            int result6 = ProductList.SelectMany(c => c.Category).Count();
            Console.WriteLine(result6);

            Console.WriteLine("\n**************Q_Num 4 **********************");
            //4. Get the total of the numbers in an array.
            int[] Arr7 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int result7 = Arr7.Sum();
            Console.WriteLine(result7);

            Console.WriteLine("\n**************Q_Num 5 **********************");
            //5.Get the total number of characters of all words in dictionary_english.
            //    txt(Read dictionary_english.txt into Array of String First).
            int result8 = Dic_Eng.Length;
            Console.WriteLine("total number of characters of all words " + result8);

            Console.WriteLine("\n**************Q_Num 6 **********************");
            //6. Get the length of the shortest word in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First).
            var short_length = Dic_Eng.Min().Length;
            Console.WriteLine("short_length " + short_length.ToString());

            Console.WriteLine("\n**************Q_Num 7 **********************");
            //7.Get the length of the longest word in dictionary_english.txt
            //    (Read dictionary_english.txt into Array of String First).
            var max_length = Dic_Eng.Max().Length;
            Console.WriteLine("Longest_length " + max_length.ToString());

            Console.WriteLine("\n**************Q_Num 8 **********************");
            //8.Get the average length of the words in dictionary_english.txt
            //    (Read dictionary_english.txt into Array of String First).
            var avg = Dic_Eng.Average(p => p.Length);
            Console.WriteLine("Avarage" + avg.ToString());
            #endregion

            ////SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS

            #region LINQ - Ordering Operators
            Console.WriteLine("\n**************Q_Num 1 **********************");
            //1. Sort a list of products by name
            Console.WriteLine("Sort a list of products by name");
            var O_result1 = ProductList.OrderBy(p => p.ProductName);
            foreach (var item in O_result1)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n**************Q_Num 2 **********************");
            //2.Uses a custom comparer to do a case -insensitive sort of the words in an array.
            String[] Arr_o1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var O_result2 = Arr_o1.OrderBy(p => ((short)p.CompareTo(p.ToLower())));
            foreach (var item in O_result2)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n**************Q_Num 3 **********************");
            //3.Sort a list of products by units in stock from highest to lowest.
            var O_result3 = ProductList.OrderByDescending(p => p.UnitsInStock);
            Console.WriteLine("Sort a list of products by units in stock from highest to lowest");
            foreach (var item in O_result3)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n**************Q_Num 4 **********************");
            //  4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            string[] Arr_o2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var O_result4 = Arr_o2.OrderBy(p => p.Length).ThenBy(p => p.TrimStart());
            foreach (var item in O_result4)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n**************Q_Num 5 **********************");
            //5.Sort first by-word length and then by a case -insensitive sort of the words in an array.
            String[] Arr_o3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var O_result5 = Arr_o3.OrderBy(p => p.Length).ThenBy(p => p.ToLower());

            foreach (var item in O_result5)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n**************Q_Num 6 **********************");
            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            var O_result6 = ProductList.OrderByDescending(p => p.Category).ThenBy(p => p.UnitPrice);

            foreach (var item in O_result6)
            {
                Console.WriteLine(item);
            }
            #endregion
            //SSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS
            #region LINQ - Element Operators
            Console.WriteLine("\n*************   LINQ - Element Operators   *********************");
            Console.WriteLine("\n**************Q_Num 1 **********************");

            //1.Get first Product out of Stock
            var E_result1=ProductList.First(o => o.UnitsInStock == 0);
            Console.WriteLine("first Product out of Stock Is "+E_result1);
            Console.WriteLine("\n**************Q_Num 2 **********************");
            
            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            var E_result2 = ProductList.FirstOrDefault(o => o.UnitPrice>1000);

            Console.WriteLine("first product whose Price > 1000Is " + E_result2);
            
            
            Console.WriteLine("\n**************Q_Num 3 **********************");
            //3.Retrieve the second number greater than 5
            int[] Arr8= { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            List<int> arr8Temp = new List<int>();
            int [] temp=new  int [Arr8.Length];
            int l = 0;
            foreach(int item in Arr8)
            {
                if (item>5)
                {
                    arr8Temp.Add(item);
                    
                }
            }
            
             temp=arr8Temp.Order().ToArray();
            Console.WriteLine("second number greater than 5 is:"+temp[1]);


            #endregion

           



        }
    }
}
