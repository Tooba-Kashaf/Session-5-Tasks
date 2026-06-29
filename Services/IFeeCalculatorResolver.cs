using ParkingManagement.Models;

namespace ParkingManagement.Services{
    public interface IFeeCalculatorResolver{
        // Returns the calculator that handles the given fee type.
        IFeeCalculator Resolve(FeeType feeType);
    }
}
