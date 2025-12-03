// See https://aka.ms/new-console-template for more information
using System;
class MedicalBot
{
    static void Main()
    {
        Console.WriteLine("=== Medical Bot Bob ===");
        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Enter symptoms (Fever/Cough/Headache):");
        string symptoms = Console.ReadLine().ToLower();

        string medication = GetPrescription(age, symptoms);

        Console.WriteLine($"\nBob's Prescription:");
        Console.WriteLine($"Age: {age} | Symptoms: {symptoms}");
        Console.WriteLine($"Medication: {medication}");

    }

    static string GetPrescription(int age, string symptoms)
    {
        if (age < 12)
        {
            if (symptoms.Contains("fever")) return "Children's Paracetamol (5ml)";  // lowercase
            if (symptoms.Contains("cough")) return "Children's Cough Syrup (5ml)";
            return "Pediatric consultation required";
        }
        else if (age < 65)
        {
            if (symptoms.Contains("fever")) return "Paracetamol 500mg";
            if (symptoms.Contains("cough")) return "Cough Syrup 10ml";
            if (symptoms.Contains("headache")) return "Ibuprofen 400mg";
            return "Rest and Hydration";
        }
        else
        {
            if (symptoms.Contains("fever")) return "Paracetamol 500mg (senior dose)";
            if (symptoms.Contains("cough")) return "Consult geriatric specialist";
            return "Senior medical consultation";
        }
    }

}