namespace RESTCar1.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public int Horespower { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Brand: {Brand}, Horespower: {Horespower}";
        }
    }
}
