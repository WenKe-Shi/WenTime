using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.StudyRecords.Commands;
using WenTime.Application.Subjects.Commands;
using WenTime.Application.Users.Commands;
using WenTime.Core.Models;

namespace WenTime.Application
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCommand, User>();
            CreateMap<UpdateUserCommand, User>();
            CreateMap<User, UserBean>();
            CreateMap<StudyRecordBean, StudyRecord>();
            CreateMap<StudyRecord, StudyRecordBean>();
            CreateMap<SubjectBean, Subject>();
            CreateMap<Subject, SubjectBean>();

            CreateMap<StudyPlan,StudyPlanBean>();
            CreateMap<StudyPlanBean, StudyPlan>();

            // Badge映射
            CreateMap<Badge, BadgeBean>();
            CreateMap<BadgeBean, Badge>();
            
            // UserBadge映射
            CreateMap<UserBadge, UserBadgeBean>()
                .ForMember(dest => dest.Badge, opt => opt.MapFrom(src => src.Badge));
            CreateMap<UserBadgeBean, UserBadge>();
        }
    }
}
