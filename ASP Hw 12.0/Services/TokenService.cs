namespace ASP_Hw_12._0.Services
{
    public class TokenService : ITokenService
    {
        public string GenerateAccessToken()
        {
            return Guid.NewGuid().ToString();
        }

        public int GetExpiration()
        {
            return 3600;
        }
    }
}
