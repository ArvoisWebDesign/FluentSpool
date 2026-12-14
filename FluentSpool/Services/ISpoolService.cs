using FluentSpool.Data;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace FluentSpool.Services
{
    public interface ISpoolService
    {
        Task<ClaimsPrincipal> GetClaimsPrincipalByAuthStateAsync(AuthenticationStateProvider authStateProvider);
        Task<Spool> GetSpoolAsync(int id);
        Task<IQueryable<Spool>> QuerySpoolsAsync(AuthenticationStateProvider authStateProvider);
        Task<List<Spool>> GetSpoolsAsync(AuthenticationStateProvider authStateProvider);
        Task AddSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider);
        Task UpdateSpoolAsync(Spool spool);
        Task DeleteSpoolAsync(int id);
        Task<Nature> GetNatureAsync(int id);
        Task<List<Nature>> GetNaturesAsync();
    }
}
