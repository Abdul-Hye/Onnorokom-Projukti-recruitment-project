using System.Threading.Tasks;

namespace AssignmentApi.Services
{
    public interface IExcelReportService
    {
        Task<byte[]> GenerateClassroomReportAsync(Guid classroomId, Guid? requestingTeacherId = null);
        Task<byte[]> GenerateAssignmentReportAsync(Guid assignmentId, Guid? requestingTeacherId = null);
    }
}
