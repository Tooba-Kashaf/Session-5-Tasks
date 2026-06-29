using System.ComponentModel.DataAnnotations;
using ParkingManagement.Models;

namespace ParkingManagement.DTOs{
    public class ParkVehicleRequestDto{
        
        [Required(ErrorMessage = "License plate is required.")]
        [RegularExpression(@"^[A-Z]{3}\d{3}\s?$", 
        ErrorMessage = "Invalid license plate format. (Example: ABC123)")]
        public string LicensePlate {get;set;}
        
        [EnumDataType(typeof(VehicleType))]
        public VehicleType VehicleType {get;set;}

        
        [EnumDataType(typeof(FeeType))]
        public FeeType FeeStrategyType  {get;set;} = FeeType.Hourly;

    }
}