namespace AuthenticateAPI
{
    public interface IAuthenticate
    {
        string GenerateToken(string userId, string username, string role);
    }
}
