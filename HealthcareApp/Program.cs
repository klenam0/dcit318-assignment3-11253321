using System;

namespace HealthcareApp
{
    public class Program
    {
        public static void Main()
        {
            var app = new HealthcareApp();
            app.SeedData();
            app.BuildPrescriptionMap();

            app.PrintAllPatients();

            Console.WriteLine("\nEnter a patient ID to view prescriptions:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                app.PrintPrescriptionsForPatient(id);
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}
