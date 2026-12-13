using FluentSpool.Data;
using Microsoft.EntityFrameworkCore;

namespace FluentSpool.Services
{
    public class SpoolService : ISpoolService
    {
        private readonly ApplicationDbContext _context;

        public SpoolService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Spool>> GetSpoolsAsync()
        {
            return await _context.Spool.Include(s => s.Nature)
                                        .ToListAsync()
                                        .ConfigureAwait(false);
        }

        public async Task<Spool> GetSpoolAsync(int id)
        {
            var spool = await _context.Spool.Include(s => s.Nature)
                                            .FirstOrDefaultAsync(s => s.Id == id)
                                            .ConfigureAwait(false);
            if (spool == null)
            {
                throw new Exception("spool not found");
            }
            return spool;
        }

        public async Task AddSpoolAsync(Spool spool)
        {
            _context.Spool.Add(spool);
            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task UpdateSpoolAsync(Spool spool)
        {
            _context.Entry(spool).State = EntityState.Modified;
            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task DeleteSpoolAsync(int id)
        {
            var spool = await _context.Spool.FindAsync(id).ConfigureAwait(false);
            if (spool != null)
            {
                _context.Spool.Remove(spool);
                await _context.SaveChangesAsync().ConfigureAwait(false);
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
    }
}
