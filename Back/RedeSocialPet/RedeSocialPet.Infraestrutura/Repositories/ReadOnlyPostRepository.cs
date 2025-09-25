using Microsoft.EntityFrameworkCore;
using RedeSocialPet.Domain.Entities;
using RedeSocialPet.Domain.Repositories;
using RedeSocialPet.Infraestrutura.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RedeSocialPet.Infraestrutura.Repositories
{
    public class ReadOnlyPostRepository : IReadOnlyPostRepository
    {
        private readonly AppDbContext _context;

        public ReadOnlyPostRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Post>> GetRecentPostsAsync(int page = 1, int pageSize = 20)
        {
            // Validação para evitar valores negativos
            page = Math.Max(1, page);
            pageSize = Math.Max(1, Math.Min(pageSize, 100)); // Limita a 100 itens por página

            return await _context.Posts
                .Include(p => p.Analysis)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking() // Melhor performance para consultas de leitura
                .ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(Guid id)
        {
            return await _context.Posts
                .Include(p => p.Analysis)
                .AsNoTracking() // Melhor performance para consultas de leitura
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}