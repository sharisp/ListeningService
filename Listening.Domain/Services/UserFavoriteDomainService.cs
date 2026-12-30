using Listening.Domain.Entities;
using Listening.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listening.Domain.Services
{
    public class UserFavoriteDomainService(
        IEpisodeRepository episodeRepository,
        IUserFavoriteRepository userFavoriteRepository)
    {
        public async Task AddFavorite(UserFavorite userFavorite)
        {
            var existingEpisode = await userFavoriteRepository.FindUserFavoriteAsync(userFavorite.UserId, userFavorite.EpisodeId);
            // Check if the episode is already in the user's favorites
            if (existingEpisode == null)
            {
                userFavoriteRepository.Add(userFavorite);
            }

        }

        public async Task RemoveFavorite(long userId, long episodeId)
        {
            var existingEpisode = await userFavoriteRepository.FindUserFavoriteAsync(userId, episodeId);
            // Check if the episode is already in the user's favorites
            if (existingEpisode != null)
            {
                userFavoriteRepository.Remove(existingEpisode.Id);
            }
        }

        public async Task<List<Episode>> GetUserFavoriteEpisodes(long userId)
        {
            var favoriteEpisodeIds = (await userFavoriteRepository.GetFavoritesByUidAsync(userId)).Select(uf => uf.EpisodeId).ToList();
            return await episodeRepository.GetByIds(favoriteEpisodeIds);
        }
    }
}
