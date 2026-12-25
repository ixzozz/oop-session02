//Q01


//a)  class Reference Type: byt5azen fel Heap, byensa5 el reference bas, byed3am el inheritance
//    struct Value Type: byt5azen fel Stack , byensa5 el data nafsaha, mafesh feh inheritance men class aw struct tany 


//b) 3ashan el class byb3at el reference badal ma yensa5 data kbeera kol mara, w byed3am inheritance  


//Q02

//a) Parent class: Shipment

//b) Child class: ExpressShipment

//c) El member el mawroos: TrackingCode

//d) 3ashan n3id este5dam el code  w ay ta3deel ykoon fe makan wa7ed bas w n2alel el tekraar wel errors



using System;

namespace SmartDeliverySystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string centerName = ReadNonEmptyString("Enter Delivery Center Name: ");
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine();
            Console.WriteLine("--- Enter Standard Shipment Data ---");
            string stdCode = ReadNonEmptyString("Tracking Code: ");
            string stdDesc = ReadNonEmptyString("Description: ");
            decimal stdWeight = ReadPositiveDecimal("Weight (KG): ");
            decimal stdFee = ReadNonNegativeDecimal("Delivery Fee (EGP): ");
            DeliveryAddress stdAddress = ReadAddress();
            StandardShipment standardShipment = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee, stdAddress);

            Console.WriteLine();
            Console.WriteLine("--- Enter Express Shipment Data ---");
            string expCode = ReadNonEmptyString("Tracking Code: ");
            string expDesc = ReadNonEmptyString("Description: ");
            decimal expWeight = ReadPositiveDecimal("Weight (KG): ");
            decimal expFee = ReadNonNegativeDecimal("Delivery Fee (EGP): ");
            DeliveryAddress expAddress = ReadAddress();
            decimal extraFee = ReadNonNegativeDecimal("Extra Fee (EGP): ");
            ExpressShipment expressShipment = new ExpressShipment(expCode, expDesc, expWeight, expFee, expAddress, extraFee);

            Console.WriteLine();
            Console.WriteLine("--- Enter International Shipment Data ---");
            string intCode = ReadNonEmptyString("Tracking Code: ");
            string intDesc = ReadNonEmptyString("Description: ");
            decimal intWeight = ReadPositiveDecimal("Weight (KG): ");
            decimal intFee = ReadNonNegativeDecimal("Delivery Fee (EGP): ");
            DeliveryAddress intAddress = ReadAddress();
            string destCountry = ReadNonEmptyString("Destination Country: ");
            decimal customsFee = ReadNonNegativeDecimal("Customs Fee (EGP): ");
            InternationalShipment internationalShipment = new InternationalShipment(intCode, intDesc, intWeight, intFee, intAddress, destCountry, customsFee);

            Console.WriteLine();
            PrintAddResult(center.AddShipment(standardShipment));
            PrintAddResult(center.AddShipment(expressShipment));
            PrintAddResult(center.AddShipment(internationalShipment));

            Console.WriteLine();
            Console.WriteLine("===================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("===================================");
            center.PrintAllShipments();

            Console.WriteLine();
            string searchCode = ReadNonEmptyString("Enter Tracking Code to Search: ");
            Shipment foundShipment = center[searchCode];
            Console.WriteLine();
            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found:");
                Console.WriteLine();
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine();
            string removeCode = ReadNonEmptyString("Enter Tracking Code to Remove: ");
            Console.WriteLine();
            bool removed = center.RemoveShipment(removeCode);
            if (removed)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine();
            Console.WriteLine("===================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("===================================");
            center.PrintAllShipments();
        }

        private static void PrintAddResult(bool added)
        {
            if (added)
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Failed to Add Shipment (Center Full or Duplicate Tracking Code).");
            }
        }

        private static DeliveryAddress ReadAddress()
        {
            string street = ReadNonEmptyString("Street: ");
            string city = ReadNonEmptyString("City: ");
            string buildingNumber = ReadDigitsOnlyString("Building Number: ");
            return new DeliveryAddress(street, city, buildingNumber);
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Invalid input. Value cannot be empty. Please try again.");
            }
        }

        private static string ReadDigitsOnlyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    string trimmed = input.Trim();
                    bool allDigits = true;
                    foreach (char c in trimmed)
                    {
                        if (c < '0' || c > '9')
                        {
                            allDigits = false;
                            break;
                        }
                    }

                    if (allDigits)
                    {
                        return trimmed;
                    }
                }
                Console.WriteLine("Invalid input. Please enter digits only.");
            }
        }

        private static decimal ReadPositiveDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                decimal value;
                if (decimal.TryParse(input, out value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Please enter a valid number greater than 0.");
            }
        }

        private static decimal ReadNonNegativeDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                decimal value;
                if (decimal.TryParse(input, out value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Please enter a valid number greater than or equal to 0.");
            }
        }
    }
}
