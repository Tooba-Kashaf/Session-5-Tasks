using System.Threading.Tasks;
using ParkingManagement.Models;

namespace ParkingManagement.Services{
    public interface IFeeCalculator{

        // Which fee type this calculator handles. The resolver uses this
        // to map a ticket's FeeStrategyType to the right calculator.
        FeeType Type { get; }

        Task<decimal> CalculateFeeAsync(ParkingTicket ticket);
    }
}
