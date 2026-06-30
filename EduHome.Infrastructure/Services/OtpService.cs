using EduHome.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;

namespace EduHome.Services.Implaments
{
    public class OtpService : IOtpService
    {
        readonly IMemoryCache _cache;

        public OtpService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public string GenerateOtp(string email)
        {
            var otp = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            _cache.Set(email, otp, TimeSpan.FromMinutes(5));
            return otp;
        }

        public bool VerifyOtp(string email, int otp)
        {
            _cache.TryGetValue(email, out int cacheOtp);
            if (cacheOtp == otp) { _cache.Remove(email); return true; }
            return false;
        }
    }
}
