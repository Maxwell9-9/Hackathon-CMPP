public class Vehicle
{
    public string  Plate { get; set; }
    public string Size { get; set; }

    public Vehicle(string plate, string size) {
        if (string.IsNullOrEmpty(plate)) {
            throw new InvalidVehicleException("Plate cannot be null or empty");
        }
        if (size != "compact" && size != "large") {
            throw new InvalidVehicleException("Size must be either 'compact' or 'large'");
        }
        this.Plate = plate;
        this.Size = size;   

    }
}