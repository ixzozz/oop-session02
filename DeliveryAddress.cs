using System;

namespace SmartDeliverySystem
{
    public struct DeliveryAddress
    {
        private string street;
        private string city;
        private string buildingNumber;

        public string Street
        {
            get { return street; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Street cannot be empty.");
                }
                street = value.Trim();
            }
        }

        public string City
        {
            get { return city; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("City cannot be empty.");
                }
                city = value.Trim();
            }
        }

        public string BuildingNumber
        {
            get { return buildingNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !IsDigitsOnly(value.Trim()))
                {
                    throw new ArgumentException("Building number must contain digits only.");
                }
                buildingNumber = value.Trim();
            }
        }

        public DeliveryAddress(string street, string city, string buildingNumber)
        {
            if (string.IsNullOrWhiteSpace(street))
            {
                throw new ArgumentException("Street cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("City cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(buildingNumber) || !IsDigitsOnly(buildingNumber.Trim()))
            {
                throw new ArgumentException("Building number must contain digits only.");
            }

            this.street = street.Trim();
            this.city = city.Trim();
            this.buildingNumber = buildingNumber.Trim();
        }

        private static bool IsDigitsOnly(string text)
        {
            foreach (char c in text)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return text.Length > 0;
        }

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(street) && string.IsNullOrWhiteSpace(city) && string.IsNullOrWhiteSpace(buildingNumber))
            {
                return "Not Specified";
            }
            return $"{buildingNumber} {street}, {city}";
        }
    }
}
