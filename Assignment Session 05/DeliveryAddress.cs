using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public int BuildingNumber { get; set; }


        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            Street = street;
            City = city;
            BuildingNumber = buildingNumber;
        }


        public string GetFullAddress()
        {
            return $"Street: {Street}, City: {City}, Building Number: {BuildingNumber}";
        }
    }
}
