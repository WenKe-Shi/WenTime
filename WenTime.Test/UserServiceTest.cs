using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Core.Auth;
using WenTime.Core.Interfaces;
using WenTime.Core.Models;

namespace WenTime.Test
{
    public class UserServiceTest
    {
        private IUserRepository _service;
        public UserServiceTest(IUserRepository service)
        {
            _service = service;
        }

        [Fact]
        [InlineData(1005)]
        public async Task GetByIdAsyncTestAsync(int userId)
        {
            var user = await _service.GetByIdAsync(userId);
            Assert.NotNull(user.UserName);
        }

        [Fact]
        [InlineData("")]
        public async Task GetByWeChatOpenIdAsyncTest(string openId)
        {
            var user = await _service.GetByWeChatOpenIdAsync(openId);
            Assert.NotNull(user.UserName);
        }

        [Fact]
        public async Task GetAllAsyncTest()
        {
            var userList = await _service.GetAllAsync();
            Assert.NotEmpty(userList);
        }

        [Fact]
        [InlineData(1005)]
        public async Task UpdateAsyncTest(int userId)
        {
             _service.Update(new User
            {
                Id = userId,
                AvatarUrl = "",
                ExamDate = new DateTime(2025, 12, 20),
                TargetMajor = "电子信息",
                TargetSchool = "清华大学",
                DailyStudyGoal = 200,
                UserName = "Test User Name"
            });
            _service.SaveChangesAsync();
            var user = await _service.GetByIdAsync(userId);
            Assert.True(user.UserName.Contains("Test User Name"));
        }
    }
}
