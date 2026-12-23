using System;
using System.Globalization;

namespace ShippingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal VatRate = 0.07m;
            const decimal MemberDiscount = 0.10m;
            const decimal DistanceRate = 0.50m;
            const decimal ExpressFee = 50m;

            // TODO 1: รับข้อมูลผู้ส่งและพัสดุ
            Console.Write("Sender name: ");
            string? senderName = Console.ReadLine();

            Console.Write("Weight (kg): ");
            string? weightText = Console.ReadLine();

            Console.Write("Distance (km): ");
            string? distanceText = Console.ReadLine();

            Console.Write("Service (1=Standard, 2=Express): ");
            string? serviceText = Console.ReadLine();

            Console.Write("Member (Y/N): ");
            string? memberText = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            bool isWeightValid = decimal.TryParse(weightText, out decimal weight);
            bool isDistanceValid = decimal.TryParse(distanceText, out decimal distance);
            bool isServiceValid = int.TryParse(serviceText, out int service);
            bool isMember = memberText == "Y" || memberText == "y";
            bool isNotMember = memberText == "N" || memberText == "n";

            if (string.IsNullOrWhiteSpace(senderName) ||
                !isWeightValid || weight <= 0 ||
                !isDistanceValid || distance <= 0 ||
                !isServiceValid || (service != 1 && service != 2) ||
                (!isMember && !isNotMember))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณค่าจัดส่งพื้นฐาน
            decimal baseFee;
            if (weight <= 1)
            {
                baseFee = 35m;
            }
            else if (weight <= 5)
            {
                baseFee = 60m;
            }
            else if (weight <= 10)
            {
                baseFee = 100m;
            }
            else
            {
                baseFee = 150m;
            }

            // TODO 4: คำนวณค่าระยะทาง
            decimal distanceFee = distance * DistanceRate;

            // TODO 5: คำนวณค่าบริการเพิ่มเติม
            decimal extraFee = 0m;
            string serviceName = "Standard";
            if (service == 2)
            {
                extraFee = ExpressFee;
                serviceName = "Express";
            }

            // TODO 6: คำนวณส่วนลดสมาชิก
            decimal total = baseFee + distanceFee + extraFee;
            decimal discount = 0m;
            if (isMember)
            {
                discount = total * MemberDiscount;
            }

            // TODO 7: คำนวณภาษีและยอดสุทธิ
            decimal afterDiscount = total - discount;
            decimal vat = afterDiscount * VatRate;
            decimal netAmount = afterDiscount + vat;

            // TODO 8: แสดงผลลัพธ์
            Console.WriteLine();
            Console.WriteLine("=== Shipping Summary ===");
            Console.WriteLine($"Sender : {senderName}");
            Console.WriteLine($"Service : {serviceName}");
            Console.WriteLine($"Weight : {weight:N2} kg");
            Console.WriteLine($"Base fee : {baseFee:N2}");
            Console.WriteLine($"Distance fee : {distanceFee:N2}");
            Console.WriteLine($"Extra fee : {extraFee:N2}");
            Console.WriteLine($"Total : {total:N2}");
            Console.WriteLine($"Discount : {discount:N2}");
            Console.WriteLine($"VAT : {vat:N2}");
            Console.WriteLine($"Net amount : {netAmount:N2} Baht");
        }
    }
}