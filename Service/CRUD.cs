using Assignment_10._3.Data;
using Assignment_10._3.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Service
{
    public static class CRUD
    {
        public static void AddCar(Car car)
        {
            using (var db = new CarContext())
            {
                db.Add(car);
                db.SaveChanges();
            }
        }
        public static Car? GetCar(string VIN)
        {
            using (var db = new CarContext())
            {
                return db.Cars.Find(Car.FormatVIN(VIN));
            }
        }
        public static void UpdateCar(Car car)
        {
            using (var db = new CarContext())
            {
                var record = db.Cars.Find(car.VIN);
                if (record != null)
                {
                    record.Make = car.Make;
                    record.Model = car.Model;
                    record.Year = car.Year;
                    record.Price = car.Price;
                }
                db.SaveChanges();
            }
        }
        public static void DeleteCar(Car car)
        {
            using(var db = new CarContext())
            {
                db.Remove(car);
                db.SaveChanges();
            }
        }
        public static List<Car> GetAllCars()
        {
            using(var db = new CarContext())
            {
                return db.Cars.ToList();
            }
        }
    }
}
