using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PGP
{
    public partial class MainWindow : Window
    {
        // Структура пользователя
        public class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }

            public User(string username, string password, string role)
            {
                Username = username;
                Password = password;
                Role = role;
            }
        }

        // База данных пользователей
        private Dictionary<string, User> users = new Dictionary<string, User>
        {
            { "alice", new User("alice", "password123", "admin") },
            { "bob", new User("bob", "qwerty", "user") },
            { "guest", new User("guest", "guest", "guest") }
        };

        // Разрешения для ролей
        private Dictionary<string, List<string>> rolePermissions = new Dictionary<string, List<string>>
        {
            { "admin", new List<string> { "create", "read", "update", "delete" } },
            { "user", new List<string> { "read", "update" } },
            { "guest", new List<string> { "read" } }
        };

        // Текущий авторизованный пользователь
        private User currentUser = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Аутентификация пользователя
        private bool Authenticate(string username, string password, out User authenticatedUser)
        {
            authenticatedUser = null;

            if (users.TryGetValue(username, out User user) && user.Password == password)
            {
                authenticatedUser = user;
                return true;
            }

            return false;
        }

        // Проверка прав пользователя
        private bool Authorize(User user, string action)
        {
            if (user == null || !rolePermissions.TryGetValue(user.Role, out List<string> permissions))
                return false;

            return permissions.Contains(action);
        }

        // Обработчик кнопки входа
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Authenticate(username, password, out User user))
            {
                currentUser = user;
                UpdateUIAfterLogin();
                txtStatus.Text = $"Вход выполнен: {username}";
            }
            else
            {
                MessageBox.Show("Неверное имя пользователя или пароль", "Ошибка аутентификации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Ошибка аутентификации";
            }
        }

        // Обновление интерфейса после входа
        private void UpdateUIAfterLogin()
        {
            // Обновление информации о пользователе
            txtAuthStatus.Text = $"Аутентификация успешна!";
            txtUserRole.Text = $"Роль: {currentUser.Role}";
            txtUserRole.Visibility = Visibility.Visible;

            // Очистка полей ввода
            txtPassword.Clear();

            // Обновление панели разрешений
            UpdatePermissionsPanel();
        }

        // Обновление панели разрешений
        private void UpdatePermissionsPanel()
        {
            permissionsPanel.Children.Clear();

            // Список всех возможных действий
            string[] actions = { "create", "read", "update", "delete" };

            foreach (var action in actions)
            {
                // Создание элемента для каждого действия
                Border border = new Border
                {
                    BorderBrush = System.Windows.Media.Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(0, 0, 0, 5),
                    CornerRadius = new CornerRadius(5)
                };

                StackPanel panel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(10, 5, 10, 5)
                };

                // Иконка разрешения
                TextBlock icon = new TextBlock
                {
                    Text = Authorize(currentUser, action) ? "✓" : "✗",
                    FontWeight = FontWeights.Bold,
                    Foreground = Authorize(currentUser, action) ?
                        System.Windows.Media.Brushes.Green :
                        System.Windows.Media.Brushes.Red,
                    Width = 20,
                    Margin = new Thickness(0, 0, 10, 0)
                };

                // Название действия
                TextBlock actionText = new TextBlock
                {
                    Text = GetActionDisplayName(action),
                    FontWeight = FontWeights.SemiBold,
                    Width = 100,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center
                };

                // Описание действия
                TextBlock description = new TextBlock
                {
                    Text = GetActionDescription(action),
                    Foreground = System.Windows.Media.Brushes.DimGray,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center
                };

                // Статус разрешения
                TextBlock status = new TextBlock
                {
                    Text = Authorize(currentUser, action) ? "РАЗРЕШЕНО" : "ЗАПРЕЩЕНО",
                    FontWeight = FontWeights.Bold,
                    Foreground = Authorize(currentUser, action) ?
                        System.Windows.Media.Brushes.DarkGreen :
                        System.Windows.Media.Brushes.DarkRed,
                    Margin = new Thickness(20, 0, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Right
                };

                panel.Children.Add(icon);
                panel.Children.Add(actionText);
                panel.Children.Add(description);
                panel.Children.Add(status);

                border.Child = panel;
                permissionsPanel.Children.Add(border);
            }
        }

        // Получение отображаемого имени действия
        private string GetActionDisplayName(string action)
        {
            switch (action)
            {
                case "create":
                    return "Создание";
                case "read":
                    return "Чтение";
                case "update":
                    return "Обновление";
                case "delete":
                    return "Удаление";
                default:
                    return action;
            }
        }

        // Получение описания действия
        private string GetActionDescription(string action)
        {
            switch (action)
            {
                case "create":
                    return "Создание новых записей";
                case "read":
                    return "Просмотр существующих записей";
                case "update":
                    return "Редактирование существующих записей";
                case "delete":
                    return "Удаление записей";
                default:
                    return "Действие";
            }
        }
    }
}
