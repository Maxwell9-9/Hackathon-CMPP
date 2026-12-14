using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

class ParkingLot
{
    private List<ParkingSpot> parkingSpots;

    public ParkingLot(List<ParkingSpot> spots)
    {
        parkingSpots = spots;
    }

    public void ParkVehicle(Vehicle vehicle)
    {
        foreach (var spot in parkingSpots)
        {
            if (spot.Available && spot.Size == vehicle.Size)
            {
                spot.Available = true;
                Console.WriteLine($"Vehicle {vehicle.Plate} parked in spot {spot.Id}");
                spot.Available = false;
                return;
            }
        }
        Console.WriteLine($"No available spot for vehicle {vehicle.Plate}");
    }

    public void RemoveParkingSpot(string plate)
    {
        foreach (var spot in parkingSpots)
        {
            if (!spot.Available) 
            {
                spot.Available = false;
                Console.WriteLine($"Vehicle {plate} removed from spot {spot.Id}");
                return;
            }
        }
        throw new SpotNotOccupiedException($"No vehicle with plate {plate} found in the parking lot.");
    }

    public void AddParkingSpot(ParkingSpot spot)
    {
        parkingSpots.Add(spot);
        Console.WriteLine($"Parking spot {spot.Id} added.");
    }

    private ParkingSpot FindAvailableSpot(string size)
    {
        foreach (var spot in parkingSpots)
        {
            if (spot.Available && spot.Size == size)
            {
                Console.WriteLine($"Found available spot {spot.Id} for size {size}");
                return spot;
            }
        }
        throw new ParkingSpotNotAvailableException($"No available parking spot for size {size}.");
    }
}