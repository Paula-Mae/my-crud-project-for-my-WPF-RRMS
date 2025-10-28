using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// ============================================================================
// APPLICATION LAYER - Service Interfaces
// ============================================================================

namespace RJCode.Application.Interfaces
{
    using RJCode.Application.DTOs;

    public interface IAuthenticationService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<OperationResult> LogoutAsync();
        Task<OperationResult> RequestPasswordResetAsync(PasswordResetRequest request);
        Task<OperationResult> ResetPasswordAsync(PasswordResetConfirm request);
        Task<bool> ValidateTokenAsync(string token);
    }

    public interface IUserService
    {
        Task<OperationResult> CreateUserAsync(CreateUserRequest request);
        Task<OperationResult> UpdateUserAsync(UpdateUserRequest request);
        Task<OperationResult> DeleteUserAsync(int userId);
        Task<UserDto> GetUserByIdAsync(int userId);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<OperationResult> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> HasPermissionAsync(int userId, string permission);
    }

    public interface IProductService
    {
        Task<OperationResult> CreateProductAsync(ProductDto product);
        Task<OperationResult> UpdateProductAsync(ProductDto product);
        Task<OperationResult> DeleteProductAsync(int productId);
        Task<ProductDto> GetProductByIdAsync(int productId);
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
    }

    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
        Task<bool> SendPasswordResetEmailAsync(string to, string resetToken);
        Task<bool> SendWelcomeEmailAsync(string to, string username);
    }

    public interface IEncryptionService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
        string Encrypt(string plainText);
        string Decrypt(string cipherText);
        string GenerateToken();
    }

    public interface IValidationService
    {
        ValidationResult ValidateUser(CreateUserRequest request);
        ValidationResult ValidateProduct(ProductDto product);
        bool IsValidEmail(string email);
        bool IsStrongPassword(string password);
    }
}
