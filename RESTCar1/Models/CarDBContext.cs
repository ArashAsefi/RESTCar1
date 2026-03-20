using Microsoft.EntityFrameworkCore;

namespace RESTCar1.Models
{
    public class CarDBContext :DbContext
    {
        public CarDBContext(DbContextOptions<CarDBContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
    }
}
