namespace ConsoleApp9;

public static class UserService
{
    private static List<User> users = new List<User>();
    public static string RegisterUser(string userName, string password, bool isAdmin = false)
    {   
        User newUser = new User(userName, password,  isAdmin);
        foreach (User user in users)
        {
            if (user.userName.Equals(newUser.userName))
            {
                return $"User {user.userName} is already registered";
            }
        }
        users.Add(newUser);
        return $"User {newUser.userName} is registered";
    }

    public static string LoginUser(string userName, string password)
    {
        foreach (User user in users)
        {
            if (user.userName.Equals(userName) && user.password.Equals(password))
            {
                return $"User {user.userName} is logged in";
            }
        }
        return "incorrect username or password";
    }

    public static string changePassword(string userName, string newPassword)
    {
        foreach (User user in users)
        {
            if (user.userName.Equals(userName))
            {
                user.password = newPassword;
                return $"User {user.userName} is changed password";
            }
        }
        return "incorrect username";
    }
    
}