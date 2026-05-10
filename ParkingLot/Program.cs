// Things to improve
//enter and exit methods can be improved by using a dictionary to track parked vehicles and their corresponding parking spots, allowing for faster lookups and more efficient management of parking space availability. Additionally, implementing a reservation system for parking spots could enhance user experience by allowing drivers to book spots in advance, reducing the likelihood of full occupancy and improving overall parking lot efficiency.
// Ensure every class is responsible for its own data and behavior,e.g ParkingLotService adhering to the Single Responsibility Principle. For instance, the ParkingLotService class should focus solely on managing parking lot operations, while the ParkingSpot class should handle its own state and behavior related to parking spot management. This separation of concerns will lead to cleaner, more maintainable code.
//Steps
//Get it working
//review every class and method to ensure they adhere to the Single Responsibility Principle, making sure each class has a clear
// and you can seperate them using Dependency Injection if needed. For example, the ParkingLotService class should only be responsible for managing parking lot operations, while the ParkingSpot class should handle its own state and behavior related to parking spot management. This separation of concerns will lead to cleaner, more maintainable code.
//parkingspot
ParkingSpot yamalParkingSpot = new ParkingSpot(1,"Yamal", ParkingSpotSize.Small);
ParkingSpot pedriParkingSpot = new ParkingSpot(2, "Pedri", ParkingSpotSize.Small);
ParkingSpot gaviParkingSpot = new ParkingSpot(3, "Gavi", ParkingSpotSize.Medium);

ParkingSpot mbappeParkingSpot = new ParkingSpot(1, "Mbappe", ParkingSpotSize.Small);
ParkingSpot judeParkingSpot = new ParkingSpot(2, "Jude", ParkingSpotSize.Small);
ParkingSpot viniParkingSpot = new ParkingSpot(3, "Vini", ParkingSpotSize.Medium);

ParkingSpot alvarezParkingSpot = new ParkingSpot(1, "Alvarez", ParkingSpotSize.Large);
ParkingSpot greizParkingSpot = new ParkingSpot(2, "Griez", ParkingSpotSize.Small);
ParkingSpot lookmanParkingSpot = new ParkingSpot(3, "Lookman", ParkingSpotSize.Medium);

//Floor
Floor floorBarcelona = new Floor(1, "Barcelona");
floorBarcelona.AddParkingSpotToFloor(yamalParkingSpot);
floorBarcelona.AddParkingSpotToFloor(pedriParkingSpot);
floorBarcelona.AddParkingSpotToFloor(gaviParkingSpot);
//floorBarcelona.DisplayFloorParkingSpots();

Floor floorMadrid = new Floor(2, "Madrid");
floorMadrid.AddParkingSpotToFloor(mbappeParkingSpot);
floorMadrid.AddParkingSpotToFloor(judeParkingSpot);
floorMadrid.AddParkingSpotToFloor(viniParkingSpot);
//floorMadrid.DisplayFloorParkingSpots();

Floor floorAth = new Floor(3, "ATH");
floorAth.AddParkingSpotToFloor( alvarezParkingSpot);
floorAth.AddParkingSpotToFloor( greizParkingSpot);
floorAth.AddParkingSpotToFloor(lookmanParkingSpot);
//floorAth.DisplayFloorParkingSpots();


// ParkingLot
ParkingLot laliga = new ParkingLot(1, "Laliga");
laliga.AddFloorToParkingLot(floorBarcelona);
laliga.AddFloorToParkingLot(floorMadrid);
laliga.AddFloorToParkingLot(floorAth);
//laliga.DisplayFloors();

Vehicle vehicle1 = new Vehicle(1, VehicleType.Bike);
Vehicle vehicle2 = new Vehicle(2, VehicleType.Car);
Vehicle vehicle3 = new Vehicle(3, VehicleType.Truck);
Vehicle vehicle4 = new Vehicle(4, VehicleType.Bike);
Vehicle vehicle5 = new Vehicle(5, VehicleType.Bike);
Vehicle vehicle6 = new Vehicle(6, VehicleType.Bike);
Vehicle vehicle7 = new Vehicle(7, VehicleType.Bike);
Vehicle vehicle8 = new Vehicle(8, VehicleType.Bike);
Vehicle vehicle9 = new Vehicle(9, VehicleType.Bike);
Vehicle vehicle10 = new Vehicle(10, VehicleType.Car);
ParkingLotService ParkingLotService = new ParkingLotService();
ParkingLotService.Enter(vehicle1, laliga);
ParkingLotService.Enter(vehicle2, laliga);
ParkingLotService.Enter(vehicle3, laliga);
ParkingLotService.Enter(vehicle4, laliga);
ParkingLotService.Enter(vehicle5, laliga);
ParkingLotService.Enter(vehicle6, laliga);
ParkingLotService.Enter(vehicle7, laliga);
ParkingLotService.Enter(vehicle8, laliga);
ParkingLotService.Enter(vehicle9, laliga);
ParkingLotService.Enter(vehicle10, laliga);
//ParkingLotService.ShowUnAvailableSpots(laliga);
//ParkingLotService.ShowAvailableSpots(laliga);


public class ParkingLotService
{
    public void Enter(Vehicle vehicle, ParkingLot parkingLot)
    {
        foreach (Floor floor in parkingLot.Floors)
        {
            foreach (ParkingSpot spot in floor.ParkingSpots)
            {
                if (spot.VehicleId == vehicle.Id)
                {
                    Console.WriteLine(
                        $"Vehicle {vehicle.Id} is already parked in spot {spot.Name}"
                    );

                    return;
                }
            }
        }

        foreach (Floor floor in parkingLot.Floors)
        {
            foreach (ParkingSpot spot in floor.ParkingSpots)
            {
                Console.WriteLine(
                    $"Id: {spot.Id}, Name: {spot.Name}, Size: {spot.Size}, Availability: {spot.Status}"
                );

                if (spot.Status == Availability.Available && spot.CanFit(vehicle))
                {
                    spot.AssignSpot(vehicle);

                    Console.WriteLine(
                        $"{vehicle.Type} assigned to spot {spot.Name}"
                    );

                    return;
                }
            }
        }

        Console.WriteLine("No compatible parking spot available.");
    }

    public void Exit(Vehicle vehicle, ParkingLot parkingLot)
    {
        foreach (Floor floor in parkingLot.Floors)
        {
            foreach (ParkingSpot spot in floor.ParkingSpots)
            {
                if (spot.VehicleId == vehicle.Id)
                {
                    Ticket ticket = spot.ExitSpot();
                    decimal fee = CalculateParkingFee(ticket);

                    Console.WriteLine(
    $"Vehicle {vehicle.Id} exited from spot {spot.Name}. Fee: {fee}"
);

                    return;
                }
            }
        }

        Console.WriteLine("Vehicle not found.");
    }
    private decimal CalculateParkingFee(Ticket ticket)
    {
        TimeSpan duration = DateTime.Now - ticket.EntryTime;

        double totalHours = Math.Ceiling(duration.TotalHours);

        decimal ratePerHour = 5m;

        return (decimal)totalHours * ratePerHour;
    }
    public void ShowAvailableSpots(ParkingLot parkingLot)
    {
        Console.WriteLine("Available Spots:");

        foreach (Floor floor in parkingLot.Floors)
        {
            foreach (ParkingSpot spot in floor.ParkingSpots)
            {
                if (spot.Status == Availability.Available)
                {
                    Console.WriteLine(
                        $"Floor: {floor.Name}, Spot: {spot.Name}, Size: {spot.Size}"
                    );
                }
            }
        }
    }

    public void ShowUnAvailableSpots(ParkingLot parkingLot)
    {
        Console.WriteLine("Occupied Spots:");

        foreach (Floor floor in parkingLot.Floors)
        {
            foreach (ParkingSpot spot in floor.ParkingSpots)
            {
                if (spot.Status == Availability.NotAvailable)
                {
                    Console.WriteLine(
                        $"Floor: {floor.Name}, Spot: {spot.Name}, VehicleId: {spot.VehicleId}"
                    );
                }
            }
        }
    }
}
public class ParkingLot 
{
    public int Id {  get; set; }
    public string Name { get; set; }

    private List<Floor> floors = new();

    public IReadOnlyList<Floor> Floors => floors;

    public ParkingLot(int id, string name)
    {
        Id = id;
        Name = name;
    }
    public void AddFloorToParkingLot(Floor floor)
    {
        floors.Add(floor);
    }
    public void DisplayFloors()
    {
       foreach (var floor in Floors)
        {
            Console.WriteLine(Name);
        }
    }

   
}


public class Floor
{
    public int Id { get; set; }
    public string Name { get; set; }

    private List<ParkingSpot> parkingSpots { get; set; } = new();
    public IReadOnlyList<ParkingSpot> ParkingSpots => parkingSpots;
    public Floor(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void AddParkingSpotToFloor(ParkingSpot parkingSpot)
    {
        parkingSpots.Add(parkingSpot);
    }

    public void DisplayFloorParkingSpots()
    {
       
        foreach (var item in ParkingSpots)
        {
            Console.WriteLine(item.Name);
        }
    }
}

public class Ticket
{
    public int VehicleId { get; set; }
    public DateTime EntryTime { get; set; }

    public Ticket(int vehicleId)
    {
        VehicleId = vehicleId;
        EntryTime = DateTime.Now;
    }
}
public class ParkingSpot
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Ticket? Ticket { get; set; }
    public int? VehicleId { get; set; }

    public Availability Status { get; set; }
    public ParkingSpotSize Size { get; set; }


    public bool IsAvailable => Status == Availability.Available;
    public ParkingSpot(int id,string name, ParkingSpotSize size)  
    {
        Id = id;
        Name = name;
        Size = size;
        Status = Availability.Available;
    }

    public bool CanFit(Vehicle vehicle)
    {
        if (vehicle.Type == VehicleType.Bike)
            return true;

        if (vehicle.Type == VehicleType.Car)
            return Size == ParkingSpotSize.Medium || Size == ParkingSpotSize.Large;

        if (vehicle.Type == VehicleType.Truck)
            return Size == ParkingSpotSize.Large;

        return false;
    }

    public void AssignSpot(Vehicle vehicle)
    {
        if (Status != Availability.Available)
        {
            throw new Exception("Spot not available");
        }

        VehicleId = vehicle.Id;
        Ticket = new Ticket(vehicle.Id);
        Status = Availability.NotAvailable;
    }

    public Ticket ExitSpot()
    {
        if (Status != Availability.NotAvailable)
        {
            throw new Exception("You cannot exit from an available spot");
        }

        Ticket ticket = Ticket!;

        VehicleId = null;
        Ticket = null;
        Status = Availability.Available;

        return ticket;
    }

}

public enum Availability
{
    Available,
    NotAvailable
}
public enum ParkingSpotSize
{
    Small,
    Medium,
    Large
}

public class Vehicle
{
    public int Id { get; set; }
    public VehicleType Type { get; set; }
    public Vehicle(int id, VehicleType type)
    {
        Id = id;
        Type = type;
    }
}


public enum VehicleType
{
    Bike,
    Car,
    Truck
}