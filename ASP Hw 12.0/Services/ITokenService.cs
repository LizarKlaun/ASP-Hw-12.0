namespace ASP_Hw_12._0.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken();
        int GetExpiration();
    }
}
