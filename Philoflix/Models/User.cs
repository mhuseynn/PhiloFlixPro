using Philoflix.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Philoflix.Models
{
    public class User : NotificationService
    {
        private string? username;

        public string Username
        {
            get { return username!; }
            set { username = value; OnPropertyChanged(); }
        }
        //----------------------------------------------------------------------
        private string? email;

        public string Email
        {
            get { return email!; }
            set { email = value; OnPropertyChanged(); }
        }

        private string? password;
        //----------------------------------------------------------------------
        public string Password
        {
            get { return password!; }
            set { password = value; OnPropertyChanged(); }
        }


        public User()
        {
            username = null;
            email = null;
            password = null;
        }

        public User(string? username, string? email, string? password)
        {
            Username = username!;
            Email = email!;
            Password = password!;
        }
    }
}
