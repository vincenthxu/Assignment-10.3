using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Model
{
    public class Car
    {
        private string _vin = "";
        private string _year = "";
        [Key]
        public required string VIN
        {
            get => _vin;
            set => _vin = FormatVIN(value);
        }
        public string? Make { get; set; }
        public string? Model { get; set; }
        public string Year
        {
            get => _year;
            set
            {
                int year = int.Parse(value);
                _year = year > 1800 && year < DateTime.Today.Year ? year.ToString() : throw new ArgumentException("Invalid year!");
            }
        }
        public double Price { get; set; } = 20_000;
        public static string FormatVIN(string s) => int.Parse(s).ToString().PadLeft(17, '0');
    }
}
