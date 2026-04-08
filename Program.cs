
using System;
using System.Diagnostics.CodeAnalysis;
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
            Console.WriteLine("7. Practice 7 — Temperature Converter");
            Console.WriteLine("8. Practice 8 — Password Strength Checker");
            Console.WriteLine("9. Practice 9 — Simple Statistics Calculator");
            Console.WriteLine("10.Practice 10 — Session Timer");
            Console.WriteLine("11.Practice 11 — Magic Number Generator");
            Console.WriteLine("12.Practice 12 — Inspirational Day Message");
            Console.WriteLine("13.Practice 13 — Flexible Discount Calculator");
            Console.WriteLine("14.Practice 14 — Configurable Report Header");
            Console.WriteLine("15.Practice 15 — Smart Product Search");
            Console.WriteLine("16. Exit");
            Console.WriteLine("Enter the option number:");

        }
        public static void PrintDailyGreeting()
        {
            Console.WriteLine("Good morning, Trainee!");
            Console.WriteLine("Today's date: " + DateTime.Now.ToString("dd/MM/yyyy"));
            Console.WriteLine("Current time: " + DateTime.Now.ToString("hh:mm tt"));
            Console.WriteLine("Let's code something great today!");
        }


      


        public static void PrintInvoiceHeader(string customerName, string invoiceDate)
        {

            Console.WriteLine("========================================");
            Console.WriteLine("INVOICE");
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            customerName = textInfo.ToTitleCase(customerName.Trim().ToLower());
            Console.WriteLine("Customer :" + customerName);
            Console.WriteLine("Date     :" + invoiceDate);
            Console.WriteLine("========================================");
        }




        //Public static double void ConvertTemperature(double value, string fromUnit, string toUnit)
        // {

        //     double result1 = ConvertTemperature(0, "C", "F");
        //     double result2 = ConvertTemperature(100, "C", "K");
        //     double result3 = ConvertTemperature(32, "F", "C");


        //     Console.WriteLine("0 °C → °F = " + result1);
        //     Console.WriteLine("100 °C → K = " + result2);
        //     Console.WriteLine("32 °F → °C = " + result3);
        // }



        //Public static double void ConvertTemperature(double value, string fromUnit, string toUnit)
        //{
        //    double result;
        //    if (fromUnit == "C" && toUnit == "F")
        //    {
        //        result = (value * 9.0 / 5.0) + 32;
        //    }
        //    // من °C إلى K
        //    else if (fromUnit == "C" && toUnit == "K")
        //    {
        //        result = value + 273.15;
        //    }

        //    else if (fromUnit == "F" && toUnit == "C")
        //    {
        //        result = (value - 32) * 5.0 / 9.0;
        //    }

        //    else if (fromUnit == "F" && toUnit == "K")
        //    {
        //        result = ((value - 32) * 5.0 / 9.0) + 273.15;


        //else if (fromUnit == "K" && toUnit == "C")
        //        {
        //            result = value - 273.15;
        //        }

        //        else if (fromUnit == "K" && toUnit == "F")
        //        {
        //            result = ((value - 273.15) * 9.0 / 5.0) + 32;
        //        }
        //        else
        //        {
        //            return -999;
        //        }

        //        return Math.Round(result, 2);
        //    }
        //}


        public static void PrintSessionTimer()
        {
            string sessionInfo = GetSessionInfo();
            Console.WriteLine("========================================");
            Console.WriteLine(sessionInfo);
            Console.WriteLine("========================================");
        }
        static string GetSessionInfo()
        {
            DateTime now = DateTime.Now;
            string dayOfWeek = now.DayOfWeek.ToString();
            string date = now.ToString("MMMM dd, yyyy");
            int hour = now.Hour;

            string sessionLabel;
            if (hour < 12)
            {
                sessionLabel = "Morning session";
            }
            else if (hour >= 12 && hour <= 17)
            {
                sessionLabel = "Afternoon session";
            }
            else
            {
                sessionLabel = "Evening session";
            }

            string info = $"Day: {dayOfWeek}\nDate: {date}\nHour: {hour} ({sessionLabel})";
            return info;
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
                case 4:
                    Console.WriteLine("Enter customer name:");
                    string name= Console.ReadLine();
                    Console.WriteLine("Enter date:");
                    string date= Console.ReadLine();
                    PrintInvoiceHeader(name, date);
                    break;
                case 5:
                    break;
                case 6:
                    break;
                case 7:
                    //Prin temperatureConverter();


                    break;
                case 8:
                    break;
                case 9:
                    break;

                case 10:
                    PrintSessionTimer();
                    break;
                case 11:
                    break;
                case 12:

                    break;
                case 13:
                    break;
                case 14:
                    break;
                case 15:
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
        

    