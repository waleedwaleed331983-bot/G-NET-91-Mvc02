using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Entities
{
    [Owned]
    public class Address
    {
        public string BuildingNumber { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;  
    }
}
