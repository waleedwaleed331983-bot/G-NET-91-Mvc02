namespace GymManagementSystem.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
