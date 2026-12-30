using Listening.Domain.Entities;
using Listening.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listening.Infrastructure.Repository
{
    public class UserFavoriteRepository : IUserFavoriteRepository
    {
        private readonly AppDbContext _context;

        public UserFavoriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(UserFavorite model)
        {
            _context.UserFavorites.Add(model);
        }

        public async Task<List<UserFavorite>> GetFavoritesByUidAsync(long userId)
        {
            return await _context.UserFavorites.Where(uf => uf.UserId == userId).ToListAsync();
        }

        public async Task<UserFavorite?> FindUserFavoriteAsync(long userId, long episodeId)
        {
            return await _context.UserFavorites.FirstOrDefaultAsync(uf => uf.UserId == userId && uf.EpisodeId == episodeId);
        }
        public void Remove(long id)
        {
            var entity = _context.UserFavorites.Find(id);
            if (entity != null)
            {
                _context.UserFavorites.Remove(entity);
            }
        }
    }
}   