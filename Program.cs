
using System;
using System.Globalization;

namespace FunctionTask
{
    internal class Program
    {
        public static void displayMenue()
        {
         

            
        
                Console.WriteLine("1. Practice 1 — Today's Greeting");
                Console.WriteLine("2. Practice 2 — Star Border");
                Console.WriteLine("3. Practice 3 — Random Motivational Quote");
                Console.WriteLine("4. Practice 4 — Personalised Invoice Header");
                Console.WriteLine("5. Practice 5 — Number Pattern Printer");
                Console.WriteLine("6. Practice 6 — Word Frequency Analyser");
                Console.WriteLine("7.Practice 7 — Temperature Converter");
                Console.WriteLine("8.Practice 8 — Password Strength Checker");
                Console.WriteLine("9.Practice 9 — Simple Statistics Calculator");
                Console.WriteLine("10.Practice 10 — Session Timer");
                Console.WriteLine("11.Practice 11 — Magic Number Generator");
                Console.WriteLine("12.Practice 12 — Inspirational Day Message");
                Console.WriteLine("13.Practice 13 — Flexible Discount Calculator");
                Console.WriteLine("14.Practice 14 — Configurable Report Header");
                Console.WriteLine("15.Practice 15 — Smart Product Search");
                Console.WriteLine("16. Exit");
                Console.WriteLine("Enter the option number:");

            }
          public  static void PrintDailyGreeting()
        {
            Console.WriteLine("Good morning, Trainee!");
            Console.WriteLine("Today's date: " + DateTime.Now.ToString("dd/MM/yyyy"));
            Console.WriteLine("Current time: " + DateTime.Now.ToString("hh:mm tt"));
            Console.WriteLine("Let's code something great today!");
        }


        public static void PrintInvoiceHeader()
        {


        }

       public static void Main(string[] args)
        {
                displayMenue();
                int option = int.Parse(Console.ReadLine());

                

                switch (option)
                {
                    
                    case 1:
                        PrintDailyGreeting();
                        break;

                    case 2:
                        break;

                    case 3:
                        
                        break;

                    case 16:
                        Console.WriteLine("Are you sure you want to exit? (true/false)");
                        
                        break;

                    default:
                        Console.WriteLine("Invalid option, try again.");
                        break;
                }
            }
        }

    }

    