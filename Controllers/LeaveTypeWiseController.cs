using LeaveAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypewiseController : ControllerBase
    {
        #region Configuration Fields
        private readonly LeaveContext _context;
        public LeaveTypewiseController(LeaveContext context)
        {
            _context = context;
        }
        #endregion

        #region GetAll Typewise Leaves
        [HttpGet]
        public IActionResult GetAllTypewiseLeave()
        {
            var data = _context.LeaveTypewiseLeaves.ToList();
            return Ok(data);
        }
        #endregion

        #region Get Typewise Leave By ID
        [HttpGet("{id}")]
        public IActionResult GetTypewiseLeaveById(int id)
        {
            var data = _context.LeaveTypewiseLeaves.Find(id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }
        #endregion

        #region Delete Typewise Leave
        [HttpDelete("{id}")]
        public IActionResult DeleteTypewiseLeave(int id)
        {
            var data = _context.LeaveTypewiseLeaves.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            _context.LeaveTypewiseLeaves.Remove(data);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

        #region Insert Typewise Leave
        [HttpPost]
        public IActionResult InsertTypewiseLeave(LeaveTypewiseLeave leaveTypewise)
        {
            _context.LeaveTypewiseLeaves.Add(leaveTypewise);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

        #region Update Typewise Leave
        [HttpPut("{id}")]
        public IActionResult UpdateTypewiseLeave(int id, LeaveTypewiseLeave leaveTypewise)
        {
            if (id != leaveTypewise.Id)
            {
                return BadRequest();
            }

            var existing = _context.LeaveTypewiseLeaves.Find(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Id = leaveTypewise.Id;
            existing.Year = leaveTypewise.Year;
            existing.Count = leaveTypewise.Count;

            _context.LeaveTypewiseLeaves.Update(existing);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion
    }
}
