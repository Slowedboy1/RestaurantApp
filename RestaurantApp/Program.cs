using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RestaurantApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Restaurant> restaurants = new List<Restaurant>
            {
            new Restaurant(1, "Quanjude Roast Duck", "Beijing Cuisine", 4.5),
            new Restaurant(2, "Donglaishun Hot Pot", "Hot Pot", 4.6),
            new Restaurant(3, "Din Tai Fung", "Taiwanese Cuisine", 4.7),
            new Restaurant(4, "Huguosi Snacks" ,"Snacks", 4.2),
            new Restaurant(5, "Haidilao Hot Pot", "Hot Pot", 4.8),
            new Restaurant(6, "Xibei Youmiancun", "Northwestern Cuisine", 4.3),
            };
            double avgRate = restaurants.Average(r => r.Rate);
            Console.WriteLine($"(main)Average Rating: {avgRate:F2}");
        }
    }
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public double Rate { get; set; }
        public Restaurant(int id, string name, string type, double rate)
        {
            Id = id;
            Name = name;
            Type = type;
            Rate = rate;


            Console.WriteLine($"{id}, {name}, {type}, {rate}");
        }


    }
}