namespace api.Endpoints.auth
{
    public interface IAuthService
    {
        string SignIn(string email, string password);
        string SignUp(string email, string password);
        void ChangePassword(string email, string newPassword);
    }

    public class AuthService : IAuthService
    {
        public string SignIn(string email, string password)
        {
            // TODO: Validate user, generate JWT
            return "fake-jwt-token";
        }

        public string SignUp(string email, string password)
        {
            return "User created successfully";
        }

        public void ChangePassword(string email, string newPassword)
        {
            // TODO: Update database
        }
    }
}