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

// ============================================================================
// UserManagementPage.xaml.cs - Code Behind with Full CRUD
// ============================================================================

namespace RJCode.Presentation.Pages
{
    using System.Collections.ObjectModel;
    using System.Windows;
    using System.Windows.Controls;
    using RJCode.Application.DTOs;
    using RJCode.Application.Interfaces;
    using RJCode.Presentation.Windows;

    public partial class UserManagementPage : Page
    {
        private readonly IUserService _userService;
        private ObservableCollection<UserViewModel> _users;
        private UserViewModel _selectedUser;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;

        public UserManagementPage()
        {
            InitializeComponent();
            _users = new ObservableCollection<UserViewModel>();
            LoadUsers();
        }

        public UserManagementPage(IUserService userService) : this()
        {
            _userService = userService;
        }

        private async void LoadUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                _users.Clear();

                int rowNumber = 1;
                foreach (var user in users.Skip((_currentPage - 1) * _pageSize).Take(_pageSize))
                {
                    _users.Add(new UserViewModel
                    {
                        RowNumber = rowNumber++,
                        Id = user.Id,
                        Username = user.Username,
                        FullName = user.FullName,
                        Email = user.Email,
                        Initials = GetInitials(user.FullName),
                        Roles = user.Roles,
                        ProfileImagePath = user.ProfileImagePath
                    });
                }

                UsersDataGrid.ItemsSource = _users;
                TotalRecords.Text = users.Count().ToString();

                _totalPages = (int)Math.Ceiling((double)users.Count() / _pageSize);
                PageInfo.Text = $"Showing page {_currentPage} of {_totalPages} Pages";
            }
            catch (Exception ex)
            {
                ShowNotification($"Error loading users: {ex.Message}", "error");
            }
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "??";

            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();

            return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        }

        // SEARCH FUNCTIONALITY
        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Implement real-time search
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            PerformSearch();
        }

        private async void PerformSearch()
        {
            var searchTerm = SearchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadUsers();
                return;
            }

            var allUsers = await _userService.GetAllUsersAsync();
            var filtered = allUsers.Where(u =>
                u.Id.ToString().Contains(searchTerm) ||
                u.Username.ToLower().Contains(searchTerm) ||
                u.Email.ToLower().Contains(searchTerm) ||
                u.FullName.ToLower().Contains(searchTerm));

            _users.Clear();
            int rowNumber = 1;
            foreach (var user in filtered)
            {
                _users.Add(new UserViewModel
                {
                    RowNumber = rowNumber++,
                    Id = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Email = user.Email,
                    Initials = GetInitials(user.FullName),
                    Roles = user.Roles
                });
            }

            TotalRecords.Text = filtered.Count().ToString();
        }

        // SORT FUNCTIONALITY
        private void SortBy_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (SortByComboBox.SelectedItem is ComboBoxItem selected)
            {
                var sortBy = selected.Content.ToString();
                ApplySort(sortBy);
            }
        }

        private void ApplySort(string sortBy)
        {
            var sorted = sortBy switch
            {
                "Username" => _users.OrderBy(u => u.Username).ToList(),
                "Newest" => _users.OrderByDescending(u => u.Id).ToList(),
                "Oldest" => _users.OrderBy(u => u.Id).ToList(),
                "Email" => _users.OrderBy(u => u.Email).ToList(),
                _ => _users.ToList()
            };

            _users.Clear();
            foreach (var user in sorted)
            {
                _users.Add(user);
            }
        }

        // PAGINATION
        private void PageSize_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (PageSizeComboBox.SelectedItem is ComboBoxItem selected)
            {
                var size = selected.Content.ToString();
                if (size != "Auto" && int.TryParse(size, out int pageSize))
                {
                    _pageSize = pageSize;
                    _currentPage = 1;
                    LoadUsers();
                }
            }
        }

        private void PreviousPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                LoadUsers();
            }
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                LoadUsers();
            }
        }

        // CRUD OPERATIONS
        private void AddNew_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            FormTitle.Text = "Add New User";
            UserFormPopup.Visibility = Visibility.Visible;
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is UserViewModel user)
            {
                ShowUserProfile(user);
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is UserViewModel user)
            {
                LoadUserForEdit(user);
                UserFormPopup.Visibility = Visibility.Visible;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is UserViewModel user)
            {
                _selectedUser = user;
                DeleteConfirmMessage.Text = $"Are you sure you want to delete the user?\nID: {user.Id}\nUser: {user.Username}\nName: {user.FullName}";
                DeleteConfirmPopup.Visibility = Visibility.Visible;
            }
        }

        private async void ConfirmDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser != null)
            {
                var result = await _userService.DeleteUserAsync(_selectedUser.Id);
                if (result.Success)
                {
                    ShowNotification("User deleted successfully", "success");
                    LoadUsers();
                }
                else
                {
                    ShowNotification($"Error: {result.Message}", "error");
                }
            }
            DeleteConfirmPopup.Visibility = Visibility.Collapsed;
        }

        private void CancelDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteConfirmPopup.Visibility = Visibility.Collapsed;
        }

        private async void SaveUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validate form
                if (string.IsNullOrWhiteSpace(UsernameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
                    string.IsNullOrWhiteSpace(EmployeeNameTextBox.Text))
                {
                    ShowNotification("Please fill all required fields", "error");
                    return;
                }

                // Get selected roles
                var roleIds = new List<int>();
                if (SuperAdminCheckBox.IsChecked == true) roleIds.Add(1);
                if (UserAdminCheckBox.IsChecked == true) roleIds.Add(2);
                if (BillingAdminCheckBox.IsChecked == true) roleIds.Add(3);
                if (ManagerCheckBox.IsChecked == true) roleIds.Add(4);
                if (StandardCheckBox.IsChecked == true) roleIds.Add(5);

                if (_selectedUser == null)
                {
                    // Create new user
                    var request = new CreateUserRequest
                    {
                        Username = UsernameTextBox.Text,
                        Email = EmailTextBox.Text,
                        FullName = EmployeeNameTextBox.Text,
                        Password = "DefaultPassword123!", // Should prompt for password
                        RoleIds = roleIds
                    };

                    var result = await _userService.CreateUserAsync(request);
                    if (result.Success)
                    {
                        ShowNotification("User created successfully", "success");
                        ClosePopup_Click(null, null);
                        LoadUsers();
                    }
                    else
                    {
                        ShowNotification($"Error: {result.Message}", "error");
                    }
                }
                else
                {
                    // Update existing user
                    var request = new UpdateUserRequest
                    {
                        Id = _selectedUser.Id,
                        Email = EmailTextBox.Text,
                        FullName = EmployeeNameTextBox.Text,
                        RoleIds = roleIds
                    };

                    var result = await _userService.UpdateUserAsync(request);
                    if (result.Success)
                    {
                        ShowNotification("User updated successfully", "success");
                        ClosePopup_Click(null, null);
                        LoadUsers();
                    }
                    else
                    {
                        ShowNotification($"Error: {result.Message}", "error");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error: {ex.Message}", "error");
            }
        }

        private void LoadUserForEdit(UserViewModel user)
        {
            _selectedUser = user;
            FormTitle.Text = $"Update User | ID: {user.Id}";
            UsernameTextBox.Text = user.Username;
            UsernameTextBox.IsReadOnly = true;
            EmailTextBox.Text = user.Email;
            EmployeeNameTextBox.Text = user.FullName;

            // Set roles
            SuperAdminCheckBox.IsChecked = user.Roles?.Contains("Super Admin") ?? false;
            UserAdminCheckBox.IsChecked = user.Roles?.Contains("User Admin") ?? false;
            BillingAdminCheckBox.IsChecked = user.Roles?.Contains("Billing Admin") ?? false;
            ManagerCheckBox.IsChecked = user.Roles?.Contains("Manager") ?? false;
            StandardCheckBox.IsChecked = user.Roles?.Contains("Standard") ?? false;
        }

        private void ClearForm()
        {
            _selectedUser = null;
            UsernameTextBox.Text = string.Empty;
            UsernameTextBox.IsReadOnly = false;
            EmailTextBox.Text = string.Empty;
            EmployeeNameTextBox.Text = string.Empty;
            SuperAdminCheckBox.IsChecked = false;
            UserAdminCheckBox.IsChecked = false;
            BillingAdminCheckBox.IsChecked = false;
            ManagerCheckBox.IsChecked = false;
            StandardCheckBox.IsChecked = true;
        }

        private void ClosePopup_Click(object sender, RoutedEventArgs e)
        {
            UserFormPopup.Visibility = Visibility.Collapsed;
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            // Open password change dialog
            var passwordDialog = new PasswordChangeWindow(_selectedUser?.Id ?? 0);
            passwordDialog.ShowDialog();
        }

        private void UploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                // Handle file upload
                ShowNotification("Photo uploaded successfully", "success");
            }
        }

        private void UsersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Handle selection
        }

        private void ShowUserProfile(UserViewModel user)
        {
            var profileWindow = new UserProfileWindow(user);
            profileWindow.ShowDialog();
        }

        private void ShowNotification(string message, string type)
        {
            var notification = new NotificationWindow(message, type);
            notification.Show();
        }
    }

    // VIEW MODEL
    public class UserViewModel
    {
        public int RowNumber { get; set; }
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Initials { get; set; }
        public List<string> Roles { get; set; }
        public string ProfileImagePath { get; set; }
    }
}