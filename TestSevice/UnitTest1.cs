using ConsoleApp9;

namespace TestSevice;

public class UserTest
{
    [Fact]
    public void RegisterTest()
    {
          User user = new User("testuser", "testpassword");
          string expected = $"User {user.userName} is registered";
          Assert.Equal(expected, UserService.RegisterUser(user.userName, user.password));
        
    }
    [Fact]
    public void LoginTest()
    {
        User user = new User("testuser", "testpassword");
        string expected =  $"User {user.userName} is logged in";
        Assert.Equal(expected, UserService.LoginUser(user.userName, user.password));
    }
    
}