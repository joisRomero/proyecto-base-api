using Application.DTOs.Cliente;
using Application.Features.Clientes.Commands.CrearClienteCommand;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region Commands
            CreateMap<CrearClienteCommand, Cliente>();
            #endregion

            #region DTOs
            CreateMap<Cliente, ClienteDto>();

            #endregion
        }
    }
}
