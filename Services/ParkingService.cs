using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ParkingManagement.Models;
using ParkingManagement.Data;
using ParkingManagement.Exceptions;
using ParkingManagement.DTOs;
using ParkingManagement.Mappers;
using Microsoft.EntityFrameworkCore;

namespace ParkingManagement.Services{
    public class ParkingService : IParkingService{

        private readonly ParkingDbContext _db;
        private readonly IFeeCalculatorResolver _feeResolver;

        // DI delivers BOTH the live MySQL DbContext and the fee-strategy resolver.
        public ParkingService(ParkingDbContext db, IFeeCalculatorResolver feeResolver)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _feeResolver = feeResolver ?? throw new ArgumentNullException(nameof(feeResolver));
        }

        public async Task<ParkingTicketResponseDto> IssueTicketAsync(ParkVehicleRequestDto vehicleDto){
            // Reuse the vehicle with this plate if it exists, so one car maps to
            // ONE Vehicle row with many tickets over time (not a new row each visit).
            var vehicle = await _db.Vehicles
                .FirstOrDefaultAsync(v => v.LicensePlate == vehicleDto.LicensePlate);

            if (vehicle is null){
                vehicle = ParkingMapper.ToModel(vehicleDto); // EF assigns the Id on save
                _db.Vehicles.Add(vehicle);
            }

            // A vehicle can't be in two places: reject if it already has an open ticket.
            var alreadyParked = await _db.ParkingTickets
                .AnyAsync(t => !t.IsClosed && t.VehicleId == vehicle.Id);
            if (alreadyParked){
                throw new VehicleAlreadyParkedException(vehicle.LicensePlate);
            }

            // EF cannot translate CanFitVehicle() to SQL, so pull the free spots
            // into memory first, THEN apply the polymorphic fit check in C#.
            var freeSpots = await _db.ParkingSpots
                .Where(s => !s.IsOccupied)
                .ToListAsync();
            var spot = freeSpots.FirstOrDefault(s => s.CanFitVehicle(vehicle));
            if (spot is null){
                throw new NoAvailableSpotException();
            }

            spot.Occupy(); // throws if already occupied (encapsulation)

            // No manual Id assignment — EF generates ticket.Id on SaveChanges.
            var ticket = new ParkingTicket{
                Vehicle = vehicle,
                ParkingSpot = spot,
                IssuedAt = DateTime.Now,
                IsClosed = false,
                FeeStrategyType = vehicleDto.FeeStrategyType,
            };

            _db.ParkingTickets.Add(ticket);
            await _db.SaveChangesAsync(); // inserts vehicle (if new) + ticket, updates spot

            return ParkingMapper.ToDto(ticket);
        }

        public async Task<ParkingTicketResponseDto> ProcessExitAsync(int ticketId){
            // Include the navs the mapper and fee calc need — otherwise they'd be null.
            var ticket = await _db.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket is null) throw new TicketNotFoundException(ticketId);
            if (ticket.IsClosed) throw new ClosedParkingTicketException(ticket.Id);

            // Pick the right strategy with NO if/else on the fee type.
            var calculator = _feeResolver.Resolve(ticket.FeeStrategyType);

            ticket.CompletedAt = DateTime.Now;
            ticket.Fee = await calculator.CalculateFeeAsync(ticket);
            ticket.IsClosed = true;

            if (ticket.ParkingSpot is null){
                throw new SpotNotFoundException(ticket.ParkingSpotId);
            }
            ticket.ParkingSpot.Free(); // throws if already free (encapsulation)

            await _db.SaveChangesAsync(); // persists fee, closed flag, freed spot
            return ParkingMapper.ToDto(ticket);
        }

        public async Task<PagedResponseDto<ActiveVehicleResponseDto>> GetActiveTicketsAsync(int pageNumber, int pageSize){
            // Guard the inputs so bad/missing values can't break the query.
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; // cap the page size

            // Base query (no paging yet) — used for both the count and the page.
            var query = _db.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                .Where(t => !t.IsClosed)
                .OrderBy(t => t.Id); // a stable order is required for correct paging

            var totalCount = await query.CountAsync();

            var pageItems = await query
                .Skip((pageNumber - 1) * pageSize) // skip earlier pages
                .Take(pageSize)                    // take just this page
                .ToListAsync();

            // Map AFTER materializing — ParkingMapper is C#, not SQL-translatable.
            var items = pageItems
                .Select(ParkingMapper.ToActiveVehicleResponseDto)
                .ToList();

            return new PagedResponseDto<ActiveVehicleResponseDto>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<ParkingTicketResponseDto> GetTicketByIdAsync(int ticketId){
            var ticket = await _db.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            return ticket is null ? throw new TicketNotFoundException(ticketId) : ParkingMapper.ToDto(ticket);
        }

        public async Task<ICollection<ParkingTicketResponseDto>> GetTicketsByLicensePlateAsync(string licensePlate){
            
            var tickets = await _db.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                .Where(t => t.Vehicle.LicensePlate == licensePlate)
                .OrderByDescending(t => t.IssuedAt)
                .ToListAsync();

            return tickets.Select(ParkingMapper.ToDto).ToList();
        }
    }
}