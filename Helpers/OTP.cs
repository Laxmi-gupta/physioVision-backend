using StackExchange.Redis;

namespace PhysioVisionAPI.Helpers
{
    public class OTP
    {
        private readonly IDatabase _redisDb;
        public OTP(IConnectionMultiplexer redis) 
        {
            _redisDb = redis.GetDatabase();
        }

        public int generateOtp(string username)
        {
            Random random = new Random();
            int otp = random.Next(1000, 9999);
            _redisDb.StringSet($"{username}", otp, TimeSpan.FromMinutes(5));
            return otp;
        }

        public bool verifyOtp(string username, string otp)
        {
            var dbOtp = _redisDb.StringGet(username);
            if (dbOtp.IsNullOrEmpty) return false;

            return otp == dbOtp.ToString();
        }

    }
}
