using Microsoft.AspNetCore.Mvc;
using RESTCar1.Models;

namespace RESTCar1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private CarRepoList _repo;

        public CarController(CarRepoList repo)
        {
            _repo = repo;
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        // GET api/<CarController>?minimum=100&maximum=200
        [HttpGet]
        public ActionResult<IEnumerable<Car>> Get([FromQuery] int? minimum, [FromQuery] int? maximum)
        {
            IEnumerable<Car> Results = _repo.GetAll(minimum, maximum);
            if (Results == null || Results.Count() == 0)
            {
                return NotFound();
            }
            return Ok(Results);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        // GET api/<CarController>/5
        [HttpGet("{id}")]
        public ActionResult<Car> Get(int id)
        {
            Car? car = _repo.GetById(id);
            if (car == null)
            {
                return NotFound();

            }
            return Ok(car);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        // POST api/<CarController>
        [HttpPost]
        public ActionResult<Car> Post([FromBody] Car newcar)
        {
            try
            {
                _repo.Add(newcar);
                return Created($"api/bottles/[{newcar.Id}", newcar);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);

            }
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public ActionResult<Car> Put(int id, [FromBody] Car newbottle)
        {
            Car bottle = _repo.GetById(id);
            if (bottle == null)
            {
                return NotFound();
            }
            return Ok(bottle);
            //return _repo.Update(id, newbottle);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public ActionResult<Car> Delete(int id)
        {
            Car bottle = _repo.GetById(id);
            if (bottle == null)
            {
                return NotFound();
            }
            return Ok(bottle);
        }

    }
}
