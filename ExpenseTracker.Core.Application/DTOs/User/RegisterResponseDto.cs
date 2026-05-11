namespace ExpenseTracker.Core.Application.DTOs.User
{
    public class RegisterResponseDto
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public List<string>? Roles { get; set; }
        public bool HasError { get; set; }
        public string? Error { get; set; }
    }
}
