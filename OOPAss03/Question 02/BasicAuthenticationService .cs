using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss03.Question_02
{
    //In the BasicAuthenticationService class, the AuthenticateUser method
    //compares the provided username and password with the stored credentials.
    //It returns true if the user is authenticated and false otherwise.

    //The AuthorizeUser method checks if the user with the given username has
    //the specified role.It returns true if the user is authorized and false otherwise.

    internal class BasicAuthenticationService : IAuthenticationService
    {
        public string Password { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }

        public BasicAuthenticationService( string username , string password , string role)
        {
            Password=password;
            Username=username;
            Role=role;
        }

        public bool AuthenticateUser(string username, string password)
        {
            return (Username == username && Password == password);
        }

        public bool AuthorizeUser(string username, string role)
        {
            return (Username == username && Role == role);
        }

    }
}
