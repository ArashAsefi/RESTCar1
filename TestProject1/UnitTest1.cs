using Xunit;
using System.Collections.Generic;
using RESTCar1.Models;

namespace TestProject1
{
  
    
        
    public class CarRepoListTests
    {
        [Fact]
        public void Add_ShouldAddCarToList()
        {
            // Arrange: Opretter et CarRepoList uden data
            var repo = new CarRepoList(false);

            // Arrange: Opretter en ny bil
            var car = new Car { Brand = "Toyota", Horespower = 150 };

            // Act: Tilføjer bilen til repo'et
            var addedCar = repo.Add(car);

            // Assert: Tjekker at bilen er tilføjet og har fået et Id
            Assert.Equal(1, addedCar.Id);
            Assert.Single(repo.GetAll());
            Assert.Equal("Toyota", addedCar.Brand);
            Assert.Equal(150, addedCar.Horespower);
            
        }
        [Fact]
        public void GetById_ShouldReturnCorrectCar_WhenIdExists()
        {
            // Arrange: Opret repo med standarddata
            var repo = new CarRepoList(); // inkluderer 4 biler

            // Act: Hent bil med ID 1 (første bil i listen)
            var car = repo.GetById(1);

            // Assert: Tjek at bilen ikke er null og har forventet brand
            Assert.NotNull(car);
            Assert.Equal(1, car.Id);
            Assert.Equal("zokuki", car.Brand);
        }


    }
}

