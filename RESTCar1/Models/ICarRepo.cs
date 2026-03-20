namespace RESTCar1.Models
{
    public interface ICarRepo
    {
        Car Add(Car car);
        IEnumerable<Car> GetAll(int? horespowerAtLeast = null, int? maximum = null, string sortBy = null);

        Car? GetById(int id);
        Car Remove(int id);
        Car? Update(int id, Car data);
    }
}
