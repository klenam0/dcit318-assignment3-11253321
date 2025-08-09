using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolGradingApp
{
    public class StudentResultProcessor
    {
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            var students = new List<Student>();

            using (var reader = new StreamReader(inputFilePath))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(',');

                    // Validate number of fields
                    if (parts.Length != 3)
                        throw new MissingFieldException($"Line '{line}' does not have all required fields.");

                    // Parse ID
                    if (!int.TryParse(parts[0].Trim(), out int id))
                        throw new FormatException($"Invalid ID format in line: {line}");

                    string fullName = parts[1].Trim();

                    // Parse Score
                    if (!int.TryParse(parts[2].Trim(), out int score))
                        throw new InvalidScoreFormatException($"Invalid score format for student '{fullName}'.");

                    students.Add(new Student(id, fullName, score));
                }
            }

            return students;
        }

        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                foreach (var student in students)
                {
                    writer.WriteLine(student.ToString());
                }
            }
        }
    }
}
