using Pract12.data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract12.Service
{
    public class RolesService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public static ObservableCollection<Models.Role> Roles { get; set; } = new();
        public void GetAll()
        {
            var roles = _db.Roles.ToList();
            Roles.Clear();
            foreach (var role in roles)
                Roles.Add(role);
        }
        public int Commit() => _db.SaveChanges();
        public RolesService()
        {
            GetAll();
        }
        public void Add(Models.Role role)
        {
            var _role = new Models.Role
            {
                Title = role.Title,
            };
            _db.Add<Models.Role>(_role);
            Commit();
            Roles.Add(_role);
        }
        public void Remove(Models.Role role)
        {
            _db.Remove<Models.Role>(role);
            if (Commit() > 0)
                if (Roles.Contains(role))
                    Roles.Remove(role);
        }
        public void LoadRelation(Models.Role role, string relation)
        {
            var entry = _db.Entry(role);
            var navigation = entry.Metadata.FindNavigation(relation)
            ?? throw new InvalidOperationException($"Navigation '{relation}' not found");
            if (navigation.IsCollection)
            {
                entry.Collection(relation).Load();
            }
            else
            {
                entry.Reference(relation).Load();
            }
        }

    }
}
