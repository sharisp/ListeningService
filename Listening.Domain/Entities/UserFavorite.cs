using Domain.SharedKernel.BaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listening.Domain.Entities
{
    public class UserFavorite:BaseEntity
    {
        public long UserId { get; private set; }
        public long EpisodeId { get; private set; }
        public DateTimeOffset? CreateDateTime { get; set; } 
        private UserFavorite()
        {
        }
        public UserFavorite(long userId, long episodeId)
        {
            this.UserId = userId;
            this.EpisodeId = episodeId;
            this.CreateDateTime = DateTimeOffset.Now;
        }
    }
}
