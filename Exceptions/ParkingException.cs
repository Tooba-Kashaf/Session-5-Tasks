using System;
using ParkingManagement.Models;

namespace ParkingManagement.Exceptions{
    public class SpotAlreadyOccupiedException: Exception{
        public SpotAlreadyOccupiedException(int spotId): 
            base($"Parking spot {spotId} is already occupied."){}
    }

    public class SpotAlreadyFreeException: Exception{
        public SpotAlreadyFreeException(int spotId): 
            base($"Parking spot {spotId} is already free."){}
    }

    public class SpotNotFoundException: Exception{
        public SpotNotFoundException(int spotId): 
            base($"Parking spot with ID {spotId} not found."){}
    }

    public class NoAvailableSpotException: Exception{
        public NoAvailableSpotException(): 
            base("No available parking spots."){}
    }

    public class ClosedParkingTicketException: Exception{
        public ClosedParkingTicketException(int ticketId): 
            base($"Parking ticket with ID {ticketId} already closed."){}
    }
    public class TicketNotFoundException: Exception{
        public TicketNotFoundException(int ticketId): 
            base($"Parking ticket with ID {ticketId} not found."){}
    }

    public class VehicleAlreadyParkedException: Exception{
        public VehicleAlreadyParkedException(string licensePlate): 
            base($"Vehicle with license plate {licensePlate} is already parked."){}
    }

    public class InvalidLoginException: Exception{
        public InvalidLoginException(): 
            base($"Invalid username or password."){}
    }

}