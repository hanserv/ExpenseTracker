namespace ExpenseTracker.Core.Application.DTOs.User
{
    public class DeleteResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
    }
}
