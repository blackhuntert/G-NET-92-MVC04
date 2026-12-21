namespace GymManagementSystem.Services;

// What a service tells the controller: success, or a message (and optionally the field it belongs to)
public class ServiceResult
{
    public bool Success { get; private set; }
    public string? Error { get; private set; }
    public string Field { get; private set; } = string.Empty;

    public static ServiceResult Ok() => new() { Success = true };
    public static ServiceResult Fail(string error, string field = "") => new() { Error = error, Field = field };
}
