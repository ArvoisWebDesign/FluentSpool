using FluentSpool.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using System.Security.Claims;

namespace FluentSpool.Services
{
    public class SpoolService(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : ISpoolService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<ClaimsPrincipal> GetClaimsPrincipalByAuthStateAsync(AuthenticationStateProvider authStateProvider)
        {
            var authState = await authStateProvider.GetAuthenticationStateAsync();
            var claimsPrincipal = authState.User;
            return claimsPrincipal;
        }

        public async Task<List<Spool>> GetSpoolsAsync(AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);

                return await _context.Spool.Where(s => s.ApplicationUserId == applicationUserId)
                                            .Include(s => s.Nature)
                                            .ToListAsync()
                                            .ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<IQueryable<Spool>> QuerySpoolsAsync(AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);

                var query = _context.Spool.Where(s => s.ApplicationUserId == applicationUserId)
                                            .Include(s => s.Nature);

                return query;
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<Spool> GetSpoolByIdAsync(int spoolId, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var applicationUserId = _userManager.GetUserId(claimsPrincipal);

                var spool = await _context.Spool.Include(s => s.Nature)
                                            .FirstOrDefaultAsync(s => s.Id == spoolId && s.ApplicationUserId == applicationUserId)
                                            .ConfigureAwait(false);
                if (spool == null)
                {
                    throw new Exception("spool not found");
                }
                return spool;
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task AddSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                spool.ApplicationUserId = _userManager.GetUserId(claimsPrincipal);
                _context.Spool.Add(spool);
                await _context.SaveChangesAsync().ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task UpdateSpoolAsync(Spool spool, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                _context.Entry(spool).State = EntityState.Modified;
                await _context.SaveChangesAsync().ConfigureAwait(false);
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task DeleteSpoolAsync(int spoolId, AuthenticationStateProvider authStateProvider)
        {
            var claimsPrincipal = await GetClaimsPrincipalByAuthStateAsync(authStateProvider).ConfigureAwait(false);

            if (claimsPrincipal.Identity is not null && claimsPrincipal.Identity.IsAuthenticated)
            {
                var spool = await _context.Spool.FindAsync(spoolId).ConfigureAwait(false);
                if (spool != null)
                {
                    _context.Spool.Remove(spool);
                    await _context.SaveChangesAsync().ConfigureAwait(false);
                }
            }
            else
            {
                throw new Exception("User not authenticated");
            }
        }

        public async Task<Nature> GetNatureAsync(int id)
        {
            var nature = await _context.Nature.FindAsync(id).ConfigureAwait(false);
            if (nature == null)
            {
                throw new Exception("Nature not found");
            }
            return nature;
        }

        public async Task<List<Nature>> GetNaturesAsync()
        {
            return await _context.Nature.ToListAsync().ConfigureAwait(false);
        }
    }
}
