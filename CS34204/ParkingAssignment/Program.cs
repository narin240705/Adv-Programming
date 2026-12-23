using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;

            int choice;

            // TODO 1: สร้างเมนูและวนซ้ำ
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    choice = -1;
                }

                switch (choice)
                {
                    case 1:
                        // เริ่มรอบใหม่ ค่าสะสมทุกตัวเป็นศูนย์
                        decimal totalRevenue = 0m;
                        int motorcycleCount = 0;
                        int carCount = 0;

                        int vehicleCount;
                        Console.Write("Vehicle count: ");
                        while (!int.TryParse(Console.ReadLine(), out vehicleCount) ||
                               vehicleCount < 1 || vehicleCount > 20)
                        {
                            Console.WriteLine("Invalid input.");
                            Console.Write("Vehicle count: ");
                        }

                        // TODO 3: วนรับประเภทรถและชั่วโมง
                        for (int i = 1; i <= vehicleCount; i++)
                        {
                            int vehicleType;
                            Console.Write($"Vehicle {i} type (1/2): ");
                            while (!int.TryParse(Console.ReadLine(), out vehicleType) ||
                                   (vehicleType != 1 && vehicleType != 2))
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write($"Vehicle {i} type (1/2): ");
                            }

                            int hours;
                            Console.Write("Hours: ");
                            while (!int.TryParse(Console.ReadLine(), out hours) ||
                                   hours < 1 || hours > 24)
                            {
                                Console.WriteLine("Invalid input.");
                                Console.Write("Hours: ");
                            }

                            // TODO 4: เลือกอัตราและส่วนลด
                            decimal rate = 0m;
                            switch (vehicleType)
                            {
                                case 1:
                                    rate = MotorcycleRate;
                                    break;
                                case 2:
                                    rate = CarRate;
                                    break;
                            }

                            decimal discountRate;
                            if (hours >= 10)
                            {
                                discountRate = HighDiscount;
                            }
                            else if (hours >= 5)
                            {
                                discountRate = MediumDiscount;
                            }
                            else
                            {
                                discountRate = 0m;
                            }

                            // TODO 5: คำนวณและสะสมผลรายคัน
                            decimal feeBeforeDiscount = hours * rate;
                            decimal discount = feeBeforeDiscount * discountRate;
                            decimal netFee = feeBeforeDiscount - discount;
                            totalRevenue += netFee;

                            if (vehicleType == 1)
                            {
                                motorcycleCount++;
                            }
                            else
                            {
                                carCount++;
                            }

                            Console.WriteLine($"Fee: {netFee:N2} Baht");
                        }

                        // TODO 6: แสดงรายงานและกลับสู่เมนู
                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {vehicleCount}");
                        Console.WriteLine($"Motorcycles: {motorcycleCount}");
                        Console.WriteLine($"Cars: {carCount}");
                        Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                        break;

                    case 0:
                        Console.WriteLine("Goodbye.");
                        break;

                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }
            } while (choice != 0);
        }
    }
}