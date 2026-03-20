namespace RESTCar1.Models
{
    public class CarRepoList: ICarRepo
    {
        private List<Car> cars = new List<Car>();
        private int nextId = 1;

        public CarRepoList(bool includeData = true)
        {
            if (includeData)
            {
                Add(new Car { Brand = "Volvo", Horespower = 200 });
                Add(new Car { Brand = "BMW", Horespower = 250 });
                Add(new Car { Brand = "Audi", Horespower = 220 });
                Add(new Car { Brand = "Mercedes", Horespower = 300 });
            }

        }
        public IEnumerable<Car> GetAll(int? minimum = null, int? maximum = null, string sortBy = null)
        {
            //en kopi af listen så den ikke kan ændres udefra(den shalowcopy som ikke helt sikre)
            //return new List<Bottle>(bottles);
            IEnumerable<Car> result = cars.AsReadOnly();
            //filtrering
            if (minimum != null)
            {
                result = result.Where(c => c.Horespower >= minimum);
            }
            if (maximum != null)
            {
                result = result.Where(b => b.Horespower <= maximum);
            }




            //sortering
            if (sortBy != null)
            {
                if (sortBy == "volume")
                {
                    result = result.OrderBy(c => c.Horespower).ToList();
                }
                else if (sortBy == "description")
                {
                    result = result.OrderBy(b => b.Brand).ToList();
                }
            }

            return result;

        }





        public Car Add(Car car)
        {
            car.Id = nextId++;
            cars.Add(car);
            return car;
        }

        public Car? GetById(int id)
        {
            return cars.FirstOrDefault(c => c.Id == id);
        }

        public Car Remove(int id)
        {
            var car = GetById(id);
            if (car != null)
            {
                cars.Remove(car);
                return car;
            }
            else
            {
                return null;
            }
        }

        public Car? Update(int id, Car data)
        {
            Car? car = GetById(id);
            if (car != null)
            {
                car.Brand = data.Brand;
                car.Horespower = data.Horespower;
                return car;
            }
            return null;
        }
    }
}
