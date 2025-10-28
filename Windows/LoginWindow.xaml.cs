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


// LoginWindow.xaml.cs
namespace RJCode.Presentation
{
    using System.Windows;
    using System.Windows.Input;
    using RJCode.Application.DTOs;
    using RJCode.Presentation.Views;
    using RJCode.Presentation.Presenters;

    public partial class LoginWindow : Window, ILoginView
    {
        private readonly LoginPresenter _presenter;

        public LoginWindow(LoginPresenter presenter)
        {
            InitializeComponent();
            _presenter = presenter;
        }

        public string Username
        {
            get => UsernameTextBox.Text;
            set => UsernameTextBox.Text = value;
        }

        public string Password
        {
            get => PasswordBox.Password;
            set => PasswordBox.Password = value;
        }

        public event EventHandler LoginClicked;
        public event EventHandler ForgotPasswordClicked;

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginClicked?.Invoke(this, EventArgs.Empty);
        }

        private void ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            ForgotPasswordClicked?.Invoke(this, EventArgs.Empty);
        }

        public void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        public void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ClearForm()
        {
            Username = string.Empty;
            Password = string.Empty;
            ErrorMessage.Visibility = Visibility.Collapsed;
        }

        public void NavigateToMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}