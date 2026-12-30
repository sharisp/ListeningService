using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Listening.Domain.Entities;

namespace Listening.Infrastructure.Config
{
    public class UserFavoriteConfig : IEntityTypeConfiguration<UserFavorite>
    {
        public void Configure(EntityTypeBuilder<UserFavorite> builder)
        {
            builder.ToTable("T_UserFavorite");
           
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.UserId);
            builder.Property(e => e.Id).ValueGeneratedNever();
        }
    }
}
