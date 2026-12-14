class Vehicle
{
    private string plate { get; set; }
    private string size { get; set; }

    public Vehicle(string plate, string size) {
        if (string.IsNullorEmpty(plate)) {
            throw new InvalidVehicleException("Plate cannot be null or empty");
        }
        if (size != "compact" && size != "large") {
            throw new InvalidVehicleException("Size must be either 'compact' or 'large'");
        }
        this.plate = plate;
        this.size = size;   

        return (plate, size);
    }
}