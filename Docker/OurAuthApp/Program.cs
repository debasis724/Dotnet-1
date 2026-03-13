// See https://aka.ms/new-console-template for more information
using AuthLibrary;

Console.WriteLine("Hello, World!");
string uName, uPwd;
Console.WriteLine("Enter UserName");
uName = Console.ReadLine();
Console.WriteLine("Enter Password");
uPwd = Console.ReadLine();
Console.WriteLine(AuthLibrary.Auth.SignIn(uName, uPwd));
Console.ReadKey();