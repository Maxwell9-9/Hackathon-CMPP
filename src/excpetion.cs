class InvalidVehicleException : Exception
{
    public InvalidVehicleException(string message) : base(message)
    {
    }
}

class InvalidParkingSpotException : Exception
{
    public InvalidParkingSpotException(string message) : base(message)
    {
    }
}

class ParkingSpotNotAvailableException : Exception
{
    public ParkingSpotNotAvailableException(string message) : base(message)
    {
    }
}

class SpotNotOccupiedException : Exception
{
    public SpotNotOccupiedException(string message) : base(message)
    {
    }
}    