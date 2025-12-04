using System;

namespace lab7
{
    public class Passenger : IComparable<Passenger>
    {
        public string FullName { get; set; }
        public int ItemsCount { get; set; }
        public double TotalWeight { get; set; }

        public Passenger()
        {
            FullName = "";
            ItemsCount = 0;
            TotalWeight = 0.0;
        }

        public Passenger(string fullName, int itemsCount, double totalWeight)
        {
            FullName = fullName;
            ItemsCount = itemsCount;
            TotalWeight = totalWeight;
        }

        public int CompareTo(Passenger other)
        {
            if (other == null)
                return 1;
            return this.ItemsCount.CompareTo(other.ItemsCount);
        }

        public override string ToString()
        {
            return FullName + " | Речей: " + ItemsCount + " | Вага: " + TotalWeight.ToString("F1") + " кг";
        }
    }
}