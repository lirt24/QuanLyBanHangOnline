namespace QLBH_OnlineAPI.Services
{
    public interface IAuthService
    {
        string GenerateJwtToken(string username, string role, decimal userId);
    }
}
