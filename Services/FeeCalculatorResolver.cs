using System;
using System.Collections.Generic;
using System.Linq;
using ParkingManagement.Models;

namespace ParkingManagement.Services{
    public class FeeCalculatorResolver : IFeeCalculatorResolver{
        private readonly Dictionary<FeeType, IFeeCalculator> _calculators;

        // DI passes every registered IFeeCalculator here. We index them by the
        // Type each one advertises, so Resolve() is a plain dictionary lookup —
        // no if/else or switch on the fee type anywhere.
        public FeeCalculatorResolver(IEnumerable<IFeeCalculator> calculators){
            _calculators = calculators.ToDictionary(calculator => calculator.Type);
        }

        public IFeeCalculator Resolve(FeeType feeType){
            if (!_calculators.TryGetValue(feeType, out var calculator)){
                throw new InvalidOperationException($"No fee calculator registered for {feeType}.");
            }
            return calculator;
        }
    }
}
