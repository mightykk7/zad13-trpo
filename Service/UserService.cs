using Pract12.classes;
using Pract12.data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pract12.Models;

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
            user.CreatedAt = DateTime.Now;

            _db.Users.Add(user);
            Commit();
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
                Users.Remove(user);
            }
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users.ToList();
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
