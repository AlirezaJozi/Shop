// See https://aka.ms/new-console-template for more information

using System;
using ConsoleApp9;

static void print(Object obj)
{
    Console.WriteLine(obj);
}

UserService.RegisterUser("Admin", "1234" ,true);
print("Welcome...");
print("enter your name and password");
string name = Console.ReadLine();
string password = Console.ReadLine();
print(UserService.RegisterUser(name ,password));
