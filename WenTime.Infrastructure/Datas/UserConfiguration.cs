using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Datas
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        //添加索引约束, 字段长度设置等
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UserName).IsRequired().HasMaxLength(50);
            builder.Property(x => x.OpenId).IsRequired().HasMaxLength(200);
        }
    }
}
