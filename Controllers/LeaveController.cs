using LeaveAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static LeaveAPI.Models.LeaveTable;

namespace LeaveAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class leaveController : ControllerBase
    {
        #region Configuration Fields 
        private readonly LeaveContext _context;
        public leaveController(LeaveContext context)
        {
            _context = context;
        }
        #endregion

        #region GetAllLeaves
        [HttpGet]
        public IActionResult GetLeave()
        {
            var leave = _context.LeaveTables.ToList();
            return Ok(leave);
        }
        #endregion

        #region GetLeaveById 
        [HttpGet("{id}")]
        public IActionResult GetLeaveById(int id)
        {
            var leave = _context.LeaveTables.Find(id);
            if (leave == null)
            {
                return NotFound();
            }
            return Ok(leave);
        }
        #endregion

        #region DeleteLeaveById 
        [HttpDelete("{id}")]
        public IActionResult DeleteLeaveById(int id)
        {
            var leave = _context.LeaveTables.Find(id);

            if (leave == null)
            {
                return NotFound();
            }
            _context.LeaveTables.Remove(leave);
            _context.SaveChanges();
            return NoContent();
        }
        #endregion

       
        #region InsertLeaveType
        [HttpPost]
        public IActionResult InsertLeaveType(LeaveTypeDTO leaveTypeDTO)
        {
            var leaveType = new LeaveTable
            {
                Name = leaveTypeDTO.Name,
                Remarks = leaveTypeDTO.Remark
            };

            _context.LeaveTables.Add(leaveType);
            _context.SaveChanges();

            return NoContent();
        }
        #endregion

        #region Updateleave
        
        [HttpPut("{id}")]
        public IActionResult UpdateLeave(int id, UpdateLeaveDto dto)
        {
            
            if (id != dto.LeaveId)
                return BadRequest("ID mismatch");

            var existingLeave = _context.LeaveTables.Find(id);

            if (existingLeave == null)
                return NotFound();

            existingLeave.Name = dto.Name;
            existingLeave.Remarks = dto.Remarks;

            _context.SaveChanges();

            return Ok(existingLeave);
        }
        #endregion
    }
}
