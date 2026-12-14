using System.Text.Json;
using System.IO;

class Program
{
    static void Main()
    {
        string json = File.ReadAllText("data.json");
        JsonData data = JsonSerializer.Deserialize<JsonData>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("data.json did not contain a JSON object.");
        
        foreach (var vehicle in data.Vehicles)
        {
            try
            {
                var parkingLot = new ParkingLot(new List<ParkingSpot>(data.ParkingSpots));
                parkingLot.ParkVehicle(vehicle);
            }
            catch (InvalidVehicleException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (ParkingSpotNotAvailableException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        
    }
}

public class JsonData
{
    public required ParkingSpot[] ParkingSpots { get; set; }
    public required Vehicle[] Vehicles { get; set; }
}

public class ParkingSpot
{
    public required string Id { get; set; }
    public required string Size { get; set; }
    public bool Available { get; set; }
}

