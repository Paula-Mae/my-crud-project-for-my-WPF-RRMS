using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace RJCode.Presentation
{
    using System.Windows;
    using System.Windows.Input;
    using RJCode.Application.DTOs;
    using RJCode.Presentation.Views;
    using RJCode.Presentation.Pages;
    using RJCode.Presentation.Windows;
    using System.ComponentModel;

    public partial class MainWindow : Window, IMainView
    {
        private UserDto _currentUser;
        private Dictionary<string, MenuItem> _menuItems;

        public MainWindow()
        {
            InitializeComponent();
            InitializeMenuItems();
            NavigateToHome(null, null);
        }

        public UserDto CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                UpdateUserInfo(value);
            }
        }

        private void InitializeMenuItems()
        {
            _menuItems = new Dictionary<string, MenuItem>
            {
                ["Home"] = new MenuItem { Name = "Home", IsActive = true },
                ["Product"] = new MenuItem { Name = "Product", IsActive = false },
                ["Supplier"] = new MenuItem { Name = "Supplier", IsActive = false },
                ["Employee"] = new MenuItem { Name = "Employee", IsActive = false },
                ["UserManagement"] = new MenuItem { Name = "User management", IsActive = false },
                ["Order"] = new MenuItem { Name = "Order", IsActive = false },
                ["Customer"] = new MenuItem { Name = "Customer", IsActive = false },
                ["Financial"] = new MenuItem { Name = "Financial", IsActive = false },
                ["Report"] = new MenuItem { Name = "Report", IsActive = false }
            };
        }

        public event EventHandler<string> ModuleRequested;
        public event EventHandler LogoutRequested;
        public event EventHandler ProfileClicked;

        public void ShowModule(string moduleName)
        {
            SetActiveMenuItem(moduleName);
            PageTitle.Text = moduleName;

            switch (moduleName)
            {
                case "Home":
                    ContentFrame.Navigate(new HomePage());
                    break;
                case "Product":
                    ContentFrame.Navigate(new ProductPage());
                    break;
                case "User management":
                    ContentFrame.Navigate(new UserManagementPage());
                    break;
                default:
                    ContentFrame.Navigate(new UnderConstructionPage(moduleName));
                    break;
            }
        }

        public void UpdateUserInfo(UserDto user)
        {
            if (user != null)
            {
                UserFullName.Text = user.FullName;
                UserRole.Text = user.Roles?.FirstOrDefault() ?? "User";
            }
        }

        public void ShowNotification(string message, string type)
        {
            var notification = new NotificationWindow(message, type);
            notification.Show();
        }

        private void SetActiveMenuItem(string menuName)
        {
            foreach (var item in _menuItems.Values)
            {
                item.IsActive = false;
            }

            if (_menuItems.ContainsKey(menuName))
            {
                _menuItems[menuName].IsActive = true;
            }
        }

        // Navigation Events
        private void NavigateToHome(object sender, RoutedEventArgs e)
        {
            ShowModule("Home");
        }

        private void NavigateToProduct(object sender, RoutedEventArgs e)
        {
            ShowModule("Product");
        }

        private void NavigateToSupplier(object sender, RoutedEventArgs e)
        {
            ShowModule("Supplier");
        }

        private void NavigateToEmployee(object sender, RoutedEventArgs e)
        {
            ShowModule("Employee");
        }

        private void NavigateToUserManagement(object sender, RoutedEventArgs e)
        {
            ShowModule("User management");
        }

        private void NavigateToOrder(object sender, RoutedEventArgs e)
        {
            ShowModule("Order");
        }

        private void NavigateToCustomer(object sender, RoutedEventArgs e)
        {
            ShowModule("Customer");
        }

        private void NavigateToFinancial(object sender, RoutedEventArgs e)
        {
            ShowModule("Financial");
        }

        private void NavigateToReport(object sender, RoutedEventArgs e)
        {
            ShowModule("Report");
        }

        private void UserProfile_Click(object sender, MouseButtonEventArgs e)
        {
            ProfileClicked?.Invoke(this, EventArgs.Empty);
        }

        // Window Controls
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                MaximizeWindow(null, null);
            }
            else
            {
                DragMove();
            }
        }

        private void MinimizeWindow(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeWindow(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }

    public class MenuItem : INotifyPropertyChanged
    {
        private bool _isActive;

        public string Name { get; set; }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
