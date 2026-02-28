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
using Pract12.classes;
using Pract12.Service;
using Pract12.Models;
using System.Collections.ObjectModel;

namespace Pract12.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentFormPage.xaml
    /// </summary>
    public partial class StudentFormPage : Page
    {
        private UserService _service = new();
        public User _user = new();
        bool isEdit = false;
        public ObservableCollection<string> AvailableAvatars { get; }
        public StudentFormPage(User? _editStudent = null)
        {
            InitializeComponent();
            var rolesService = RolesService.Roles;
            AvailableAvatars = new ObservableCollection<string>
            {
                "C:\\Users\\st310-02\\Desktop\\Pract12\\Avatar\\images.png"
            };
            if (_editStudent != null)
            {
                _user = _editStudent;
                if (_user.UserProfile == null)
                    _user.UserProfile = new UserProfile();

                isEdit = true;
            }
            else
            {
                _user = new User();
                _user.UserProfile = new UserProfile();
                _user.UserProfile.AvatarUrl = AvailableAvatars[0];
                _user.Role = rolesService[0];
            }

            DataContext = _user;
        }
        private void save(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_user.Name) && !string.IsNullOrEmpty(_user.Email) && !string.IsNullOrEmpty(_user.Login) && !string.IsNullOrEmpty(_user.Password) && _user.Role != null && !string.IsNullOrEmpty(_user.UserProfile.Bio) && !string.IsNullOrEmpty(_user.UserProfile.Phone))
            {
                if (isEdit)
                    _service.Commit();
                else
                {
                    _user.CreatedAt = DateTime.Now;
                    _service.Add(_user);
                }
                MessageBox.Show("Успешно");
                NavigationService.GoBack();
            }
            else 
                MessageBox.Show("Заполните все поля","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
        }
        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
