namespace ELIOR.Modules.Employee.Domain.Entities;
internal class Employee
{
    public Guid Id { get; set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public bool Active { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

}
