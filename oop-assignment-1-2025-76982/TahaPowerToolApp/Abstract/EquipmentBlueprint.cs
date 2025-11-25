public abstract class EquipmentBlueprint
{
    public string Manufacturer { get; protected set; }
    public string Model { get; protected set; }
    public string Category { get; protected set; }

    public abstract void ShowDetails();
}