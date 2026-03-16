namespace ELIOR.Modules.Vehicle.Domain.Entities;
internal class Vehicle
{
    public Guid Id { get; set; }
    public string Mask { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Plate { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public DateTime Year { get; set; }
    public string Gearbox { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CreationDate { get; set; }

}
