using Pract12.classes;
using Pract12.data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pract12.Models;
using Microsoft.EntityFrameworkCore;

namespace Pract12.Service
{
    public class UserService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            GetAll();
        }

        public void Add(User user)
        {
            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt,
                UserProfile = user.UserProfile,
                RoleId = user.RoleId,
                Role = user.Role,
            };
            _db.Add<User>(_user);
            Commit();
            Users.Add(_user);
        }

        public void Update(User user)
        {
            Commit();
        }

        public void Remove(User user)
        {
            _db.Users.Remove(user);
            if (Commit() > 0)
            {
                if (Users.Contains(user))
                    Users.Remove(user);
            }
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users
                .Include(s => s.UserProfile)
                .Include(s => s.Role)
                .ToList();

            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
        public bool IsLoginUnique(string login)
        {
            return !_db.Users.Any(u => u.Login.ToLower() == login.ToLower());
        }

        public bool IsEmailUnique(string email)
        {
            return !_db.Users.Any(u => u.Email.ToLower() == email.ToLower());
        }

        public bool ValidatePassword(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsDigit) &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower);
        }
    }
}
