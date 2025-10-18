namespace ConsoleApp9;

public class User
{
   public string userName;
   public string password;
   public bool isAdmin;
   public int salary;
    
    public User(string userName, string password, bool isAdmin = false)
    {
        this.userName = userName;
        this.password = password;
        this.isAdmin = isAdmin;
        this.salary = 1000;
    }
}