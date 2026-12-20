using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities;

public class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
