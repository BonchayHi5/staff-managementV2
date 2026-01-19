using Microsoft.AspNetCore.Mvc;
using WedApi.Properties;

namespace YourProject.Controllers
{
    [ApiController]
    [Route("api/")]
    public class StaffController : ControllerBase
    {
        
        private readonly IStaffRepository _staffRepository;
        public StaffController(IStaffRepository staffRepository)
        {
            _staffRepository = staffRepository;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _staffRepository.GetAll();
            return Ok(new {result});
        }

        //Post add staff
        [HttpPost]
        [Route("api/add-staff")]
        public IActionResult Create([FromBody] Staff staff)
        {
            _staffRepository.Create(staff);
            return Ok();
        }

        // PUT: api/staff/1
        [HttpPost("api/update-staff")]
        public IActionResult Update(Staff staff)
        {
            _staffRepository.UpdateAsync(staff);
            return Ok();
        }

        // DELETE: api/staff/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok();
        }
    }
}