using System.Collections.Generic;
using System.Threading.Tasks;
using ParkingManagement.DTOs;

namespace ParkingManagement.Services{
    public interface IParkingService{
        Task<ParkingTicketResponseDto> IssueTicketAsync(ParkVehicleRequestDto vehicle);

        Task<ParkingTicketResponseDto> ProcessExitAsync(int ticketId);

        Task<PagedResponseDto<ActiveVehicleResponseDto>> GetActiveTicketsAsync(int pageNumber, int pageSize);

        Task<ParkingTicketResponseDto> GetTicketByIdAsync(int ticketId);

        Task<ICollection<ParkingTicketResponseDto>> GetTicketsByLicensePlateAsync(string licensePlate);
    }
}
