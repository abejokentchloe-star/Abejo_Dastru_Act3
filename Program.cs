using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace Abejo_Ativity_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Abejo Kent Chloe H. ACTIVITY 3: Two-Dimentional Array Use the Console App (.Net Framework) when developing your code.
            //Shen developing your code, identify the parts of your code structure, and and the beginning of your code,
            //you must comment on your complement name and the problem you are solving.
            //Once you are done with the activity, place your code and output in a well-formatted document(PDF format)
            //Release be mindful of the submission deadline details(date and time). NO EXTENSIONS.



            //Concept: "Weekly Weather Temperature Table"
            // Array Type: int
            // Dimension Chosen: C. 3x3
            // Each row represents a day(Monday, Tuesday, Wednesday)
            // Each column represents a time of day(Morning, Afternoon, Evening)
            // Values are temperatures in degrees Celsius
            // Initialize a 3x3 array with temperature data (rows: days, cols: time of day)
            int[,] temperatures = 
            {
                { 22, 28, 25 },  // Monday: Morning, Afternoon, Evening
                { 21, 30, 26 },  // Tuesday: Morning, Afternoon, Evening
                { 23, 29, 24 }   // Wednesday: Morning, Afternoon, Evening
            };

            string[] timeOfDay = { "Morning","Afternoon","Evening" };
            string[] days = { "Monday","Tuesday","Wednesday" };

            // Print table title
            Console.WriteLine("===== WEATHER TEMPERATURE TABLE (°C) =====\n");

            // Print column headers
            Console.Write("                 "); // For row header spacing
            for (int col = 0; col < timeOfDay.Length; col++)
            {
                Console.Write("{0,12}", timeOfDay[col]);
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', 55));

            // Print rows with day names and their temperatures
            for (int row = 0; row < temperatures.GetLength(0); row++)
            {
                Console.Write("{0,-12}", days[row]); // Row header (day name)
                for (int col = 0; col < temperatures.GetLength(1); col++)
                {
                    Console.Write("{0,12}°C", temperatures[row, col]);
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}
