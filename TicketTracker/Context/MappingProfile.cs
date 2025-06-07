using AutoMapper;
using TicketTracker.Models;

namespace TicketTracker.Mapping  // Adjust namespace as per your folder
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Example mapping:
            CreateMap<UserDetails, UserDetails>();
            //CreateMap<TicketDto, Ticket>();
        }
    }
}
