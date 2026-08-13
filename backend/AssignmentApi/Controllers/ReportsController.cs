using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AssignmentApi.Data;
using AssignmentApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.EntityFrameworkCore;

namespace AssignmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IExcelReportService _excelReportService;
        private readonly ApplicationDbContext _dbContext;

        public ReportsController(IExcelReportService excelReportService, ApplicationDbContext dbContext)
        {
            _excelReportService = excelReportService;
            _dbContext = dbContext;
        }

        [HttpGet("classroom/{classroomId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> GetClassroomReport(Guid classroomId)
        {
            var userRole = User.FindFirstValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            Guid? teacherId = null;

            if (userRole == "Teacher")
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
                if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
                teacherId = Guid.Parse(userIdStr);
            }

            try
            {
                var reportData = await _excelReportService.GenerateClassroomReportAsync(classroomId, teacherId);
                var classroom = await _dbContext.Classrooms.FindAsync(classroomId);
                var fileName = classroom != null 
                    ? $"Classroom_{classroom.Name.Replace(" ", "_")}_Report.xlsx"
                    : $"Classroom_{classroomId}_Report.xlsx";
                
                return File(reportData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("assignment/{assignmentId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> GetAssignmentReport(Guid assignmentId)
        {
            var userRole = User.FindFirstValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            Guid? teacherId = null;

            if (userRole == "Teacher")
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
                if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
                teacherId = Guid.Parse(userIdStr);
            }

            try
            {
                var reportData = await _excelReportService.GenerateAssignmentReportAsync(assignmentId, teacherId);
                var assignment = await _dbContext.Assignments.FindAsync(assignmentId);
                var fileName = assignment != null
                    ? $"Assignment_{assignment.Title.Replace(" ", "_")}_Report.xlsx"
                    : $"Assignment_{assignmentId}_Report.xlsx";
                
                return File(reportData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
