using System.Text.Json;
using System.IO;

class Program
{
    static void Main()
    {
        string json = File.ReadAllText("data.json");
        var data = JsonSerializer.Deserialize<JsonData>(json);
    }
}

public class JsonData
{
    public ParkingSpot[] ParkingSpots { get; set; }
    public Vehicle[] Vehicles { get; set; }
}

public class ParkingSpot
{
    public string Id { get; set; }
    public string Size { get; set; }
    public bool Available { get; set; }
}

public class Vehicle
{
    public string Plate { get; set; }
    public string Size { get; set; }
}