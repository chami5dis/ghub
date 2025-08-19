using System.Collections.Generic;
using System.Threading.Tasks;
using GadgetHub_Api_Host.DTOs;

namespace GadgetHub_Api_Host.Services
{
    /// <summary>
    /// Interface for administrator business logic.
    /// </summary>
    public interface IAdministratorService
    {
        Task<IEnumerable<AdministratorDto>> GetAllAdministratorsAsync();
        Task<AdministratorDto> GetAdministratorByIdAsync(int id);
        Task AddAdministratorAsync(CreateAdministratorDto administratorDto);
        Task UpdateAdministratorAsync(int id, UpdateAdministratorDto administratorDto);
        Task DeleteAdministratorAsync(int id);
    }
}