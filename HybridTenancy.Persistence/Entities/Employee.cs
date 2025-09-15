namespace HybridTenancy.Persistence.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; } = null!;
        public string Position { get; set; } = null!;
        public string DateOfJoining { get; set; } = null!;
        public decimal Salary { get; set; }
    }
}
