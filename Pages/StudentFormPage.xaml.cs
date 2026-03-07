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
        public User _currentUser = new();
        bool isEdit = false;
        public ObservableCollection<string> Avatars { get; }
        public StudentFormPage(User? _editUser = null)
        {
            InitializeComponent();
            var rolesService = RolesService.Roles;
            Avatars = new ObservableCollection<string>
            {
                "C:\\Users\\st310-02\\Desktop\\Pract12\\Avatar\\images.png"
            };
            if (_editUser != null)
            {
                _currentUser = _editUser;
                if (_currentUser.UserProfile == null)
                    _currentUser.UserProfile = new UserProfile();

                isEdit = true;
            }
            else
            {
                _currentUser = new User();
                _currentUser.UserProfile = new UserProfile();
                _currentUser.UserProfile.AvatarUrl = Avatars[0];
                _currentUser.Role = rolesService[0];
            }

            DataContext = _currentUser;
        }
        private void save(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_currentUser.Name) && !string.IsNullOrEmpty(_currentUser.Email) && !string.IsNullOrEmpty(_currentUser.Login) && !string.IsNullOrEmpty(_currentUser.Password) && _currentUser.Role != null && !string.IsNullOrEmpty(_currentUser.UserProfile.Bio) && !string.IsNullOrEmpty(_currentUser.UserProfile.Phone))
            {
                if (isEdit)
                    _service.Commit();
                else
                {
                    _currentUser.CreatedAt = DateTime.Now;
                    _service.Add(_currentUser);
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
