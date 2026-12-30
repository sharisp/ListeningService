using Listening.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listening.Domain.Interfaces
{
    public interface IUserFavoriteRepository
    {
        void Add(UserFavorite model);
        Task<List<UserFavorite>> GetFavoritesByUidAsync(long userId);
        Task<UserFavorite?> FindUserFavoriteAsync(long userId,long episodeId);
        void Remove(long id);
    }
}
