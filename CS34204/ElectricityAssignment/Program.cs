using System;
using System.Globalization;

namespace ElectricityAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal ServiceFee = 40m;
            const decimal LowRate = 3.50m;
            const decimal MediumRate = 4.20m;
            const decimal HighRate = 4.50m;

            Console.Write("Customer name: ");
            string? customerName = Console.ReadLine();

            Console.Write("Previous meter: ");
            bool isPreviousValid = int.TryParse(Console.ReadLine(), out int previousMeter);

            Console.Write("Current meter: ");
            bool isCurrentValid = int.TryParse(Console.ReadLine(), out int currentMeter);

            if (string.IsNullOrWhiteSpace(customerName) ||
                !isPreviousValid || !isCurrentValid ||
                previousMeter < 0 || currentMeter < 0 ||
                currentMeter < previousMeter)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            int unitsUsed = currentMeter - previousMeter;


            decimal ratePerUnit;
            if (unitsUsed <= 150)
            {
                ratePerUnit = LowRate;
            }
            else if (unitsUsed <= 400)
            {
                ratePerUnit = MediumRate;
            }
            else
            {
                ratePerUnit = HighRate;
            }

            decimal electricityCharge = unitsUsed * ratePerUnit;
            decimal subtotal = electricityCharge + ServiceFee;
            decimal vat = subtotal * VatRate;
            decimal totalPayment = subtotal + vat;

            Console.WriteLine();
            Console.WriteLine("=== Electricity Bill ===");
            Console.WriteLine($"Customer      : {customerName}");
            Console.WriteLine($"Units used    : {unitsUsed}");
            Console.WriteLine($"Rate per unit : {ratePerUnit:N2}");
            Console.WriteLine($"Electricity   : {electricityCharge:N2}");
            Console.WriteLine($"Service fee   : {ServiceFee:N2}");
            Console.WriteLine($"Subtotal      : {subtotal:N2}");
            Console.WriteLine($"VAT           : {vat:N2}");
            Console.WriteLine($"Total payment : {totalPayment:N2} Baht");
        }
    }
}