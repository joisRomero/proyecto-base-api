using Application.Common.Enums;
using Application.Common.Exceptions;
using Application.Common.Utils;
using Application.Common.Wrappers;
using Application.DTOs.Common;
using Application.DTOs.Usuario;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UsuarioService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Response<string>> CrearUsuario(CrearUsuarioRequest request)
        {
            var usuarioConElMismoUserName = await _userManager.FindByNameAsync(request.UserName);
            if (usuarioConElMismoUserName != null)
            {
                throw new ApiException($"El nombre de usuario {request.UserName} ya fue registrado previamente.");
            }

            var usuario = new ApplicationUser
            {
                Email = request.Email,
                FirstName = request.Nombre,
                LastName = request.Apellido,
                UserName = request.UserName,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                TenantId = Guid.NewGuid().ToString()
            };
            var usuarioConElMismoCorreo = await _userManager.FindByEmailAsync(request.Email);
            if (usuarioConElMismoCorreo != null)
            {
                throw new ApiException($"El email {request.Email} ya fue registrado previamente.");
            }
            else
            {
                var result = await _userManager.CreateAsync(usuario, request.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(usuario, Roles.Basic.ToString());
                    return new Response<string>(usuario.Id, message: Constantes.MensajeCreacion);
                }
                else
                {
                    throw new ApiException($"{result.Errors}");
                }
            }
        }

        public async Task<Response<string>> EditarUsuario(EditarUsuarioRequest request)
        {
            var usuario = await _userManager.FindByIdAsync(request.Id);
            if (usuario == null)
            {
                throw new ApiException($"No se encontró el usuario con id {request.Id}");
            }

            var usuarioConMismoUserName = await _userManager.FindByNameAsync(request.UserName);
            if (usuarioConMismoUserName != null && usuarioConMismoUserName.Id != request.Id)
            {
                throw new ApiException($"El nombre de usuario {request.UserName} ya está en uso.");
            }

            var usuarioConMismoEmail = await _userManager.FindByEmailAsync(request.Email);
            if (usuarioConMismoEmail != null && usuarioConMismoEmail.Id != request.Id)
            {
                throw new ApiException($"El email {request.Email} ya está en uso.");
            }

            usuario.FirstName = request.Nombre;
            usuario.LastName = request.Apellido;
            usuario.Email = request.Email;
            usuario.UserName = request.UserName;

            var result = await _userManager.UpdateAsync(usuario);
            if (!result.Succeeded)
            {
                throw new ApiException($"{string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            return new Response<string>(usuario.Id, message: Constantes.MensajeEdicion);
        }

        public async Task<Response<string>> EliminarUsuario(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                throw new ApiException($"No se encontró el usuario con id {id}");
            }

            usuario.State = Constantes.EstadoInactivo;
            var result = await _userManager.UpdateAsync(usuario);

            if (!result.Succeeded)
            {
                throw new ApiException($"{string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            return new Response<string>(usuario.Id, message: Constantes.MensajeEliminacion);
        }

        public async Task<Response<UsuarioDto>> ObtenerPorId(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                throw new ApiException($"No se encontró el usuario con id {id}");
            }

            var dto = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.FirstName,
                Apellido = usuario.LastName,
                UserName = usuario.UserName,
                Email = usuario.Email,
                Estado = usuario.State
            };

            return new Response<UsuarioDto>(dto);
        }

        public async Task<PagedResponseDto<IEnumerable<UsuarioDto>>> ObtenerTodo(int pageSize, int pageNumber, string? busqueda)
        {
            var query = _userManager.Users
           .AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(u =>
                    (!string.IsNullOrEmpty(u.FirstName) && u.FirstName.Contains(busqueda)) ||
                    (!string.IsNullOrEmpty(u.LastName) && u.LastName.Contains(busqueda)) ||
                    (!string.IsNullOrEmpty(u.UserName) && u.UserName.Contains(busqueda)) ||
                    (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(busqueda))
                );
            }

            var totalRecord = await query.CountAsync();

            var data = await query
                .OrderByDescending(u => u.DateCreate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UsuarioDto
                {
                    Id = u.Id,
                    Nombre = u.FirstName,
                    Apellido = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Estado = u.State,
                    FechaRegistro = u.DateCreate

                })
                .ToListAsync();

            return new PagedResponseDto<IEnumerable<UsuarioDto>>(data, totalRecord);
        }
    }
}
