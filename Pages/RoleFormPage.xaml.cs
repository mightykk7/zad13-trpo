using Pract12.Models;
using Pract12.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pract12.Pages
{
    /// <summary>
    /// Логика взаимодействия для RoleFormPage.xaml
    /// </summary>
    public partial class RoleFormPage : Page
    {
        Models.Role _role = new();
        RolesService service = new();
        bool IsEdit = false;
        public RoleFormPage(Models.Role? role = null)
        {
            InitializeComponent();
            if (role != null)
            {
                service.LoadRelation(role, "Users");
                _role = role;
                IsEdit = true;
            }
            DataContext = _role;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (IsEdit)
                service.Commit();
            else
                service.Add(_role);
            back(sender, e);
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
