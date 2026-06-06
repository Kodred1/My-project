using DIPLOM.Models;

namespace DIPLOM.Services;

public class SessionManager
{
    private static SessionManager _instance;
    public static SessionManager Instance => _instance ??= new SessionManager();

    public User CurrentUser { get; set; }
    public bool IsLoggedIn => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.IsAdmin ?? false;
    public bool ReturnToRegister { get; set; }
}