namespace TaskManagementAPI.DTOs
{
    public record UserRegisterDto(string Username, string Email, string Password);
    public record UserLoginDto(string Username, string Password);

    public record TaskDto(string Title, string? Description, DateTime DueDate);
    public record TaskUpdateDto(bool IsCompleted);
}
