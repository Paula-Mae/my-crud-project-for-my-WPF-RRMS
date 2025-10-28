// ============================================================================
// PRESENTATION LAYER - VIEW INTERFACES (MVP Pattern)
// ============================================================================

namespace RJCode.Presentation.Views
{
    using RJCode.Application.DTOs;

    public interface ILoginView
    {
        string Username { get; set; }
        string Password { get; set; }
        void ShowError(string message);
        void ShowSuccess(string message);
        void ClearForm();
        void NavigateToMainWindow();
        event EventHandler LoginClicked;
        event EventHandler ForgotPasswordClicked;
    }

    public interface IMainView
    {
        UserDto CurrentUser { get; set; }
        void ShowModule(string moduleName);
        void UpdateUserInfo(UserDto user);
        void ShowNotification(string message, string type);
        event EventHandler<string> ModuleRequested;
        event EventHandler LogoutRequested;
        event EventHandler ProfileClicked;
    }

    public interface IUserManagementView
    {
        void DisplayUsers(IEnumerable<UserDto> users);
        void ClearForm();
        void ShowError(string message);
        void ShowSuccess(string message);
        void ShowConfirmDialog(string message, Action<bool> callback);
        event EventHandler LoadUsersRequested;
        event EventHandler<CreateUserRequest> CreateUserRequested;
        event EventHandler<int> DeleteUserRequested;
        event EventHandler<int> EditUserRequested;
        event EventHandler<string> SearchRequested;
    }

    public interface IProductView
    {
        void DisplayProducts(IEnumerable<ProductDto> products);
        void ClearForm();
        void ShowError(string message);
        void ShowSuccess(string message);
        event EventHandler LoadProductsRequested;
        event EventHandler<ProductDto> SaveProductRequested;
        event EventHandler<int> DeleteProductRequested;
        event EventHandler<string> SearchRequested;
    }
}

// ============================================================================
// PRESENTATION LAYER - PRESENTERS (MVP Pattern)
// ============================================================================

namespace RJCode.Presentation.Presenters
{
    using RJCode.Application.Interfaces;
    using RJCode.Presentation.Views;

    public class LoginPresenter
    {
        private readonly ILoginView _view;
        private readonly IAuthenticationService _authService;

        public LoginPresenter(ILoginView view, IAuthenticationService authService)
        {
            _view = view;
            _authService = authService;

            _view.LoginClicked += OnLoginClicked;
            _view.ForgotPasswordClicked += OnForgotPasswordClicked;
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_view.Username) || string.IsNullOrWhiteSpace(_view.Password))
            {
                _view.ShowError("Please enter username and password");
                return;
            }

            var request = new Application.DTOs.LoginRequest
            {
                Username = _view.Username,
                Password = _view.Password
            };

            var result = await _authService.LoginAsync(request);

            if (result.Success)
            {
                _view.ShowSuccess(result.Message);
                _view.NavigateToMainWindow();
            }
            else
            {
                _view.ShowError(result.Message);
            }
        }

        private async void OnForgotPasswordClicked(object sender, EventArgs e)
        {
            // Navigate to password reset view
        }
    }

    public class MainPresenter
    {
        private readonly IMainView _view;
        private readonly IAuthenticationService _authService;

        public MainPresenter(IMainView view, IAuthenticationService authService)
        {
            _view = view;
            _authService = authService;

            _view.ModuleRequested += OnModuleRequested;
            _view.LogoutRequested += OnLogoutRequested;
            _view.ProfileClicked += OnProfileClicked;
        }

        private void OnModuleRequested(object sender, string moduleName)
        {
            _view.ShowModule(moduleName);
        }

        private async void OnLogoutRequested(object sender, EventArgs e)
        {
            await _authService.LogoutAsync();
            // Navigate to login
        }

        private void OnProfileClicked(object sender, EventArgs e)
        {
            // Show profile view
        }
    }

    public class UserManagementPresenter
    {
        private readonly IUserManagementView _view;
        private readonly IUserService _userService;

        public UserManagementPresenter(IUserManagementView view, IUserService userService)
        {
            _view = view;
            _userService = userService;

            _view.LoadUsersRequested += OnLoadUsersRequested;
            _view.CreateUserRequested += OnCreateUserRequested;
            _view.DeleteUserRequested += OnDeleteUserRequested;
            _view.SearchRequested += OnSearchRequested;
        }

        private async void OnLoadUsersRequested(object sender, EventArgs e)
        {
            var users = await _userService.GetAllUsersAsync();
            _view.DisplayUsers(users);
        }

        private async void OnCreateUserRequested(object sender, Application.DTOs.CreateUserRequest request)
        {
            var result = await _userService.CreateUserAsync(request);

            if (result.Success)
            {
                _view.ShowSuccess(result.Message);
                _view.ClearForm();
                OnLoadUsersRequested(null, null);
            }
            else
            {
                _view.ShowError(result.Message);
            }
        }

        private async void OnDeleteUserRequested(object sender, int userId)
        {
            _view.ShowConfirmDialog("Are you sure you want to delete this user?", async (confirmed) =>
            {
                if (confirmed)
                {
                    var result = await _userService.DeleteUserAsync(userId);
                    if (result.Success)
                    {
                        _view.ShowSuccess(result.Message);
                        OnLoadUsersRequested(null, null);
                    }
                    else
                    {
                        _view.ShowError(result.Message);
                    }
                }
            });
        }

        private async void OnSearchRequested(object sender, string searchTerm)
        {
            var users = await _userService.GetAllUsersAsync();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                users = users.Where(u =>
                    u.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    u.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }
            _view.DisplayUsers(users);
        }
    }
}
