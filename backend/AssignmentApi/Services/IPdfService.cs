using AssignmentApi.Models;

namespace AssignmentApi.Services
{
    public interface IPdfService
    {
        byte[] GenerateSubmissionPdf(Submission submission);
    }
}