using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Core
{
    public class JwtSettings
    {
        public string Secret {  get; set; }
        public int ExpiryHours {  get; set; }
    }
}
