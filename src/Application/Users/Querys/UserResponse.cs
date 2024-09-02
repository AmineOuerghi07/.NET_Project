namespace Application.Users.Querys
{
    public sealed record UserResponse(string username,
        string password,
        bool MFA,
        string email
        );
}
