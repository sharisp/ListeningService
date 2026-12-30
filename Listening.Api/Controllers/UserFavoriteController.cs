using Domain.SharedKernel.Interfaces;
using Listening.Api.Dtos;
using Listening.Api.Dtos.Mapper;
using Listening.Api.Helpers;
using Listening.Domain.Entities;
using Listening.Domain.Interfaces;
using Listening.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Listening.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UserFavoriteController(ICurrentUser currentUser, MemoryCacheHelper memoryCacheHelper, EpisodeMapper mapper, UserFavoriteDomainService userFavoriteDomainService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<List<EpisodeResponseDto>?>>> FindByUserId()
        {
            if (currentUser.UserId == null)
            {
                return Ok(ApiResponse<List<EpisodeResponseDto>?>.Fail(null));
            }
            var album = await memoryCacheHelper.GetOrCreateAsync<List<EpisodeResponseDto>?>($"UserFavoriteController_FindByUserId_" + currentUser.UserId, async entry =>
            {
                var info = await userFavoriteDomainService.GetUserFavoriteEpisodes(currentUser.UserId.Value);
                return mapper.ToDtos(info);
            });
            return Ok(ApiResponse<List<EpisodeResponseDto>?>.Ok(album));
        }

        [HttpPost("{episodeId}")]
        public async Task<ActionResult<ApiResponse<bool>>> AddFavorite(long episodeId)
        {
            if (currentUser.UserId == null)
            {
                return Ok(ApiResponse<bool>.Ok(false));
            }
            var userFavorite = new UserFavorite(
              currentUser.UserId.Value,
                 episodeId
            );

            await userFavoriteDomainService.AddFavorite(userFavorite);
            return Ok(ApiResponse<bool>.Ok(true));
        }
        [HttpDelete("{episodeId}")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveFavorite(long episodeId)
        {
            if (currentUser.UserId == null)
            {
                return Ok(ApiResponse<bool>.Ok(false));
            }

            await userFavoriteDomainService.RemoveFavorite(currentUser.UserId.Value, episodeId);
            return Ok(ApiResponse<bool>.Ok(true));
        }
    }
}
