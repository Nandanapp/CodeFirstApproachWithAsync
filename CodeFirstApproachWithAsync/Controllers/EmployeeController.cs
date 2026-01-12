using CodeFirstApproachWithAsnyc.Repository;
using CodeFirstApproachWithAsync.Models;
using CodeFirstApproachWithAsync.Repository;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CodeFirstApproachWithAsync.Controllers
{
    [EnableCors("CorsePolicy")]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly IEmpRepository _emprepo;
        public EmployeeController(IEmpRepository emprepo)
        {
            _emprepo = emprepo;
        }
        // GET: api/<EmployeeController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var empdata = await _emprepo.GetAllEmployee();
            return Ok(empdata);
        }

        // GET api/<EmployeeController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var emp = await _emprepo.FindByEmpId(id);
            if (emp != null)
            {
                return Ok(emp);
            }
            return NotFound();
        }

        // POST api/<EmployeeController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Employee value)
        {
            await _emprepo.AddEmp(value);
            return Ok(value);
        }

        // PUT api/<EmployeeController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Employee value)
        {
            await _emprepo.UpdateEmp(id, value);
            return Ok(value);
        }

        // DELETE api/<EmployeeController>/5
        [HttpDelete("{id}")]
       public async Task<IActionResult> Delete(int id)
        {
            await _emprepo.DeleteEmp(id);
            return Ok();
        }
    }
}
