using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
                          83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
                          62, 109, 105, 183, 110 };

            int n = data.Length;

            Console.WriteLine("==========================================================");
            Console.WriteLine("       PROBABILITY & STATISTICAL DISTRIBUTIONS            ");
            Console.WriteLine("              Prof. Samir Elmougy - Spring 2025/2026      ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("Input Data:");
            Console.WriteLine(string.Join(", ", data));
            Console.WriteLine($"\nNumber of Values (n) = {n}\n");

            
            double[] sorted = (double[])data.Clone();
            Array.Sort(sorted);

            Console.WriteLine("Sorted Data:");
            Console.WriteLine(string.Join(", ", sorted));
            Console.WriteLine();

       
         
            
            Console.WriteLine("==========================================================");
            Console.WriteLine("               PART 1: STATISTICAL MEASURES               ");
            Console.WriteLine("==========================================================\n");

            
            double mean = data.Sum() / n;
            Console.WriteLine($"(i)    Mean                  = {mean:F4}");

            
            var modeResult = ComputeMode(data);
            Console.WriteLine($"(ii)   Mode                  = {string.Join(", ", modeResult)}");

            
            double median = ComputeMedian(sorted);
            Console.WriteLine($"(iii)  Median                = {median:F4}");

            
            double variance = ComputeVariance(data, mean);
            Console.WriteLine($"(iv)   Variance              = {variance:F4}");

            
            double p20 = ComputePercentile(sorted, 20);
            Console.WriteLine($"(v)    P20 (20th Percentile) = {p20:F4}");

            
            double p50 = ComputePercentile(sorted, 50);
            Console.WriteLine($"(vi)   P50 (50th Percentile) = {p50:F4}");

         
            double q1 = ComputePercentile(sorted, 25);
            double q2 = ComputePercentile(sorted, 50);
            double q3 = ComputePercentile(sorted, 75);

            Console.WriteLine($"(vii)  Third Quartile  (Q3)  = {q3:F4}");

    
            Console.WriteLine($"(viii) Second Quartile (Q2)  = {q2:F4}");

       
            Console.WriteLine($"(ix)   Third Quartile  (Q3)  = {q3:F4}");

     
            double range = sorted[n - 1] - sorted[0];
            Console.WriteLine($"(x)    Range                 = {range:F4}");

      
            double iqr = q3 - q1;
            Console.WriteLine($"(xi)   Interquartile Range   = {iqr:F4}");

     
            double stdDev = Math.Sqrt(variance);
            Console.WriteLine($"(xii)  Standard Deviation    = {stdDev:F4}");

      
            double sumDeviations = data.Sum(x => x - mean);
            Console.WriteLine($"(xiii) Summation of Deviations = {sumDeviations:F4}");

            Console.WriteLine("==========================================================");
            Console.WriteLine("                PART 2: OUTLIER DETECTION                 ");
            Console.WriteLine("     Method: IQR Rule  (< Q1 - 1.5*IQR  OR  > Q3 + 1.5*IQR)");
            Console.WriteLine("==========================================================\n");

            double lowerBound = q1 - 1.5 * iqr;
            double upperBound = q3 + 1.5 * iqr;

            Console.WriteLine($"Q1           = {q1:F4}");
            Console.WriteLine($"Q3           = {q3:F4}");
            Console.WriteLine($"IQR          = {iqr:F4}");
            Console.WriteLine($"Lower Bound  = Q1 - 1.5 * IQR = {lowerBound:F4}");
            Console.WriteLine($"Upper Bound  = Q3 + 1.5 * IQR = {upperBound:F4}");
            Console.WriteLine();

            Console.WriteLine($"{"Value",-10} {"Status",-15}");
            Console.WriteLine(new string('-', 30));

            foreach (double value in data)
            {
                string status = (value < lowerBound || value > upperBound) ? "*** OUTLIER ***" : "Normal";
                Console.WriteLine($"{value,-10} {status,-15}");
            }

            Console.WriteLine();
            Console.WriteLine("==========================================================");
            Console.WriteLine("                        SUMMARY                           ");
            Console.WriteLine("==========================================================");

            var outliers = data.Where(x => x < lowerBound || x > upperBound).ToList();
            var normals = data.Where(x => x >= lowerBound && x <= upperBound).ToList();

            Console.WriteLine($"Total Values : {n}");
            Console.WriteLine($"Outliers     : {outliers.Count}  --> {string.Join(", ", outliers)}");
            Console.WriteLine($"Normal Values: {normals.Count}");
            Console.WriteLine("==========================================================");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

       

        
        static List<double> ComputeMode(double[] data)
        {
            var freq = data.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            int maxFreq = freq.Values.Max();
            
            if (maxFreq == 1)
                return new List<double> { double.NaN }; 
            return freq.Where(kv => kv.Value == maxFreq).Select(kv => kv.Key).OrderBy(x => x).ToList();
        }

        
        static double ComputeMedian(double[] sorted)
        {
            int n = sorted.Length;
            if (n % 2 == 1)
                return sorted[n / 2];
            else
                return (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
        }

        
        static double ComputeVariance(double[] data, double mean)
        {
            double sumSq = data.Sum(x => Math.Pow(x - mean, 2));
            return sumSq / data.Length;
        }

        
        static double ComputePercentile(double[] sorted, double percentile)
        {
            int n = sorted.Length;
            double rank = (percentile / 100.0) * n;
            int lowerIndex = (int)Math.Floor(rank);
            int upperIndex = (int)Math.Ceiling(rank);

            if (upperIndex >= n) upperIndex = n - 1;
            if (lowerIndex <= 0) return sorted[0];

            if (lowerIndex == upperIndex)
                return sorted[lowerIndex - 1];

            double fraction = rank - lowerIndex;
            return sorted[lowerIndex - 1] + fraction * (sorted[lowerIndex] - sorted[lowerIndex - 1]);
        }
    }


}
    


    