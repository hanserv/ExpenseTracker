namespace ExpenseTracker.Core.Application.DTOs.User
{
    public class RegisterDto
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
