using System;

namespace SmartDeliverySystem
{
    public class DeliveryCenter
    {
        private string centerName;
        private Shipment[] shipments;
        private int count;

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Center name cannot be empty.");
                }
                centerName = value.Trim();
            }
        }

        public int Count
        {
            get { return count; }
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return null;
                }

                string target = trackingCode.Trim();
                for (int i = 0; i < count; i++)
                {
                    if (string.Equals(shipments[i].TrackingCode, target, StringComparison.OrdinalIgnoreCase))
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
            {
                return false;
            }

            if (this[shipment.TrackingCode] != null)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            string target = trackingCode.Trim();
            for (int i = 0; i < count; i++)
            {
                if (string.Equals(shipments[i].TrackingCode, target, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            if (count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                if (i < count - 1)
                {
                    Console.WriteLine();
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine();
                }
            }
        }
    }
}
