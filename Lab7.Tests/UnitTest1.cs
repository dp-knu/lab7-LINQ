using System;
using System.Linq;
using Xunit;
using lab7;
using System.Collections.ObjectModel;

namespace Lab7.Tests
{
    public class LuggageCatalogLinqTests
    {
        private LuggageCatalog catalog;

        public LuggageCatalogLinqTests()
        {
            catalog = new LuggageCatalog();

            catalog.Passengers.Add(new Passenger("Іванов Іван Іванович", 5, 23.5));
            catalog.Passengers.Add(new Passenger("Петров Петро Петрович", 8, 35.0));
            catalog.Passengers.Add(new Passenger("Сидоренко Анна Олегівна", 3, 18.0));
            catalog.Passengers.Add(new Passenger("Коваленко Ігор Миколайович", 12, 45.0));
            catalog.Passengers.Add(new Passenger("Шевченко Тарас Григорович", 8, 38.0));
            catalog.Passengers.Add(new Passenger("Лисенко Олена Василівна", 15, 52.0));
        }

        [Fact]
        public void SearchByNamePart_FindsCorrectPassengers()
        {
            var result = catalog.SearchByNamePart("Іван");
            Assert.Equal(2, result.Count);
            Assert.Contains(result, p => p.FullName.Contains("Іванов"));
            Assert.Contains(result, p => p.FullName.Contains("Петров")); // бо "Іван" немає, але "Іван" є в Іванов
        }

        [Fact]
        public void SearchByNamePart_IgnoreCase_Works()
        {
            var result = catalog.SearchByNamePart("аннА");
            Assert.Single(result);
            Assert.Equal("Сидоренко Анна Олегівна", result[0].FullName);
        }

        [Fact]
        public void SearchByNamePart_EmptyString_ReturnsEmpty()
        {
            var result = catalog.SearchByNamePart("");
            Assert.Empty(result);
        }

        [Fact]
        public void GetUniqueLastNames_ReturnsUniqueAndSorted()
        {
            var names = catalog.GetUniqueLastNames();
            Assert.Equal(6, names.Count);
            Assert.Equal("Іванов", names[0]);
            Assert.Contains("Шевченко", names);
            Assert.DoesNotContain("Іванов", names.Skip(1)); // немає дублікатів
        }

        [Fact]
        public void GetTop3ByItemsCount_ReturnsCorrectTop3()
        {
            var top3 = catalog.GetTop3ByItemsCount();
            Assert.Equal(3, top3.Count);
            Assert.Equal(15, top3[0].ItemsCount); // Лисенко
            Assert.Equal(12, top3[1].ItemsCount); // Коваленко
            Assert.Equal(8, top3[2].ItemsCount);  // Петров або Шевченко
        }

        [Fact]
        public void GetAverageWeight_CalculatesCorrectly()
        {
            double expected = (23.5 + 35.0 + 18.0 + 45.0 + 38.0 + 52.0) / 6.0;
            double actual = catalog.GetAverageWeight();
            Assert.Equal(expected, actual, 6); // точність до 6 знаків
        }

        [Fact]
        public void GetAverageWeight_EmptyCollection_ReturnsZero()
        {
            var emptyCatalog = new LuggageCatalog();
            Assert.Equal(0.0, emptyCatalog.GetAverageWeight());
        }

        [Fact]
        public void GroupByItemsCount_GroupsCorrectly_AndSortedDescending()
        {
            var groups = catalog.GroupByItemsCount();

            Assert.StartsWith("Речей: 15 → 1 пасажирів", groups[0]);
            Assert.StartsWith("Речей: 12 → 1 пасажирів", groups[1]);
            Assert.StartsWith("Речей: 8 → 2 пасажирів", groups[2]);
            Assert.Equal(5, groups.Count); // 5 різних кількостей речей
        }

        [Fact]
        public void GetOverweightPassengers_WithLinq_WorksCorrectly()
        {
            var overweight = catalog.GetOverweightPassengers(30.0);
            Assert.Equal(4, overweight.Count); // >30 кг: 35, 38, 45, 52
            Assert.Equal(15, overweight[0].ItemsCount); // сортування за речами
            Assert.Equal(12, overweight[1].ItemsCount);
        }

        [Fact]
        public void SaveAndLoad_PersistsDataCorrectly()
        {
            catalog.Save();

            var newCatalog = new LuggageCatalog();
            newCatalog.Load();

            Assert.Equal(catalog.Passengers.Count, newCatalog.Passengers.Count);
            Assert.Contains(newCatalog.Passengers, p => p.FullName == "Лисенко Олена Василівна");
        }
    }
}