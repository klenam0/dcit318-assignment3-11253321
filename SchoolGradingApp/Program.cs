using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolGradingApp
{
    public class Program
    {
        public static void Main()
        {
            var processor = new StudentResultProcessor();
            string inputPath = "students.txt"; // input file in project folder
            string outputPath = "report.txt";

            try
            {
                List<Student> students = processor.ReadStudentsFromFile(inputPath);
                processor.WriteReportToFile(students, outputPath);
                Console.WriteLine($"Report successfully written to {outputPath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: Input file not found.");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Score format error: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Missing field error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
