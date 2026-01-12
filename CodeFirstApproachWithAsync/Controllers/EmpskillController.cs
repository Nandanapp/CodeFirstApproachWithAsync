using CodeFirstApproachWithAsync.Models;
using CodeFirstApproachWithAsync.Repository;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CodeFirstApproachWithAsync.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpskillController : ControllerBase
    {
        private readonly IEmployeeRepo _emprepo;  
        public EmpskillController(IEmployeeRepo emprepo)
        {
            _emprepo = emprepo;
        }
        // GET: api/<EmpskillController>
        //[HttpGet]
        //public async Task<IActionResult> Get()
        //{
        //    var empdata = await _emprepo.GetSkills();
        //    return Ok(empdata);
        //}

        // GET api/<EmpskillController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            List<EmpSkills> skills = await _emprepo.GetSkills(id);
            return Ok(skills);
        }

        // POST api/<EmpskillController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Employee value)
        {
            await _emprepo.AddEmployee(value);
            return Ok(value);
        }

        // PUT api/<EmpskillController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Employee value)
        {
            await _emprepo.UpdateEmployee(id, value);
            return Ok(value);
        }

        // DELETE api/<EmpskillController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _emprepo.DeleteEmployee(id);
            return Ok();
        }
    }
}
