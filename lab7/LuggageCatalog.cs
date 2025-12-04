using lab7;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace lab7
{
    public class LuggageCatalog
    {
        public ObservableCollection<Passenger> Passengers { get; set; }

        private string FilePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "luggage_lab7.txt"); }
        }

        public LuggageCatalog()
        {
            Passengers = new ObservableCollection<Passenger>();
        }

        public ObservableCollection<Passenger> GetOverweightPassengers(double minWeight)
        {
            var result = Passengers
                .Where(p => p.TotalWeight > minWeight)
                .OrderBy(p => p.ItemsCount)
                .ToList();

            return new ObservableCollection<Passenger>(result);
        }

        public ObservableCollection<Passenger> SearchByNamePart(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return new ObservableCollection<Passenger>();

            string lower = search.ToLower();
            var result = Passengers.Where(p => p.FullName.ToLower().Contains(lower)).ToList();
            return new ObservableCollection<Passenger>(result);
        }

        public List<string> GetUniqueLastNames()
        {
            return Passengers
                .Select(p => p.FullName.Split(' ')[0])
                .Distinct()
                .OrderBy(s => s)
                .ToList();
        }

        public ObservableCollection<Passenger> GetTop3ByItemsCount()
        {
            var result = Passengers
                .OrderByDescending(p => p.ItemsCount)
                .Take(3)
                .ToList();
            return new ObservableCollection<Passenger>(result);
        }

        public double GetAverageWeight()
        {
            if (Passengers.Count == 0) return 0;
            return Passengers.Average(p => p.TotalWeight);
        }

        public ObservableCollection<string> GroupByItemsCount()
        {
            var groups = Passengers
                .GroupBy(p => p.ItemsCount)
                .OrderByDescending(g => g.Key);

            var result = new ObservableCollection<string>();
            foreach (var g in groups)
            {
                result.Add("Речей: " + g.Key + " → " + g.Count() + " пасажирів");
            }
            return result;
        }

        public void Save()
        {
            var lines = new List<string>();
            foreach (var p in Passengers)
                lines.Add(p.FullName + "|" + p.ItemsCount + "|" + p.TotalWeight);
            File.WriteAllLines(FilePath, lines);
        }

        public void Load()
        {
            if (!File.Exists(FilePath)) return;

            Passengers.Clear();
            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 3 && int.TryParse(parts[1], out int c) && double.TryParse(parts[2], out double w))
                {
                    Passengers.Add(new Passenger(parts[0], c, w));
                }
            }
        }
    }
}