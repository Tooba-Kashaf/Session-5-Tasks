using System;
using System.Threading.Tasks;
using ParkingManagement.Models;

namespace ParkingManagement.Services{

    public class HourlyFeeCalculator : IFeeCalculator{
        public FeeType Type => FeeType.Hourly;

        public Task<decimal> CalculateFeeAsync(ParkingTicket ticket){
            var end = ticket.CompletedAt ?? DateTime.Now;
            // Round partial hours up; always charge at least 1 hour.
            var hours = Math.Max(1, Math.Ceiling((end - ticket.IssuedAt).TotalHours));
            return Task.FromResult((decimal)hours * 50m); // Rs 50 per hour
        }
    }

    public class DailyFeeCalculator : IFeeCalculator{
        public FeeType Type => FeeType.Daily;

        public Task<decimal> CalculateFeeAsync(ParkingTicket ticket){
            var end = ticket.CompletedAt ?? DateTime.Now;
            var days = Math.Max(1, Math.Ceiling((end - ticket.IssuedAt).TotalDays));
            return Task.FromResult((decimal)days * 500m); // Rs 500 per day
        }
    }

    public class FlatFeeCalculator : IFeeCalculator{
        public FeeType Type => FeeType.Flat;

        public Task<decimal> CalculateFeeAsync(ParkingTicket ticket){
            return Task.FromResult(200m); // Rs 200 flat
        }
    }
}
