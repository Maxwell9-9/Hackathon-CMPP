Smart Parking Allocation System
1. Project Description
The Smart Parking Allocation System is designed to assign parking spots based on vehicle size, parking spot availability, and vehicle arrival order.
The system is designed for two different vehicle sizes: compact and large. Compact vehicles are first directed to compact parking spots. If no compact parking spots are available, they can use large parking spots. Large vehicles can only use large parking spots and cannot use compact parking spots.
Vehicles are processed in their arrival order. When a vehicle leaves the parking lot, its previously occupied parking spot becomes available again. The system detects when no suitable parking spot is available for an arriving vehicle and informs the user.

2. Programming Language Choice and Justification
C# was selected for this project because it provides strong support for object-oriented programming, parallel programming, and exception handling. It allows us to organise the system into different classes and methods. C# also provides built-in libraries that help us check parking spot availability in parallel and manage errors effectively.

3. System Design Overview
The system uses three main classes: Vehicle, ParkingSpot, and ParkingLot. Each class has different features.
- Vehicle: Stores vehicle information such as the licence plate and vehicle size (compact or large).
- ParkingSpot: Stores parking spot information such as the spot ID, size, and availability status.
- ParkingLot: Manages parking spot allocation, vehicle arrival order, parking spot availability, and the release of occupied parking spots.

4. Parallel Programming
Parallel programming is used to check the availability of multiple parking spots at the same time. The system checks the size and availability of parking spots before assigning a suitable spot to a vehicle. This allows the system to perform availability checks concurrently while maintaining vehicle arrival order and parking allocation rules.

5. Exception Handling Strategy
Exception handling is used to manage errors and prevent the program from crashing. The system handles invalid vehicle information, invalid parking spot information, and situations where no suitable parking spots are available. When an error occurs, the system informs the user with a clear error message and continues running.

6.Instructions to Run the Program

1. Install the .NET SDK.
2. Clone or download the project from GitHub.
3. Open the project folder in Visual Studio or Visual Studio Code.
4. Open the terminal in the folder containing the .csproj file.
5. Run the program using the "dotnet run" command.
6. Follow the instructions displayed in the console to use the parking system.
