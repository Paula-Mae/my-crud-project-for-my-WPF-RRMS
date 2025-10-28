using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ============================================================================
// APPLICATION LAYER - Service Implementations
// ============================================================================

namespace RJCode.Application.Services
{
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using RJCode.Application.DTOs;
    using RJCode.Application.Interfaces;
    using RJCode.Domain.Entities;
    using RJCode.Domain.Interfaces;

    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;
        private readonly IEmailService _emailService;

        public AuthenticationService(
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService,
            IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _encryptionService = encryptionService;
            _emailService = emailService;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByUsernameAsync(request.Username);

                if (user == null)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    };
                }

                if (!_encryptionService.VerifyPassword(request.Password, user.PasswordHash))
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    };
                }

                // Update last login
                user.LastLogin = DateTime.Now;
                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                var roles = await _unitOfWork.Roles.GetRolesByUserIdAsync(user.Id);

                return new LoginResponse
                {
                    Success = true,
                    Message = "Login successful",
                    User = new UserDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        FullName = user.FullName,
                        ProfileImagePath = user.ProfileImagePath,
                        LastLogin = user.LastLogin,
                        Roles = roles.Select(r => r.RoleName).ToList()
                    },
                    Token = _encryptionService.GenerateToken()
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = $"Login failed: {ex.Message}"
                };
            }
        }

        public async Task<OperationResult> RequestPasswordResetAsync(PasswordResetRequest request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);

                if (user == null)
                {
                    // Don't reveal if email exists
                    return OperationResult.SuccessResult("If the email exists, a reset link has been sent.");
                }

                // Generate reset token
                user.ResetToken = _encryptionService.GenerateToken();
                user.ResetTokenExpiry = DateTime.Now.AddHours(2);

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // Send reset email
                await _emailService.SendPasswordResetEmailAsync(user.Email, user.ResetToken);

                return OperationResult.SuccessResult("If the email exists, a reset link has been sent.");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Password reset request failed: {ex.Message}");
            }
        }

        public async Task<OperationResult> ResetPasswordAsync(PasswordResetConfirm request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByResetTokenAsync(request.Token);

                if (user == null)
                {
                    return OperationResult.FailureResult("Invalid or expired reset token");
                }

                user.PasswordHash = _encryptionService.HashPassword(request.NewPassword);
                user.ResetToken = null;
                user.ResetTokenExpiry = null;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return OperationResult.SuccessResult("Password has been reset successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Password reset failed: {ex.Message}");
            }
        }

        public Task<OperationResult> LogoutAsync()
        {
            // Implement logout logic (clear session, tokens, etc.)
            return Task.FromResult(OperationResult.SuccessResult("Logged out successfully"));
        }

        public Task<bool> ValidateTokenAsync(string token)
        {
            // Implement token validation logic
            return Task.FromResult(!string.IsNullOrEmpty(token));
        }
    }

    public class EncryptionService : IEncryptionService
    {
        private readonly string _encryptionKey = "RJCode2024SecureKey!@#$%"; // Should be in config

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        public string Encrypt(string plainText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(_encryptionKey.PadRight(32).Substring(0, 32));
                aes.IV = new byte[16];

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        public string Decrypt(string cipherText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(_encryptionKey.PadRight(32).Substring(0, 32));
                aes.IV = new byte[16];

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(cipherText)))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

        public string GenerateToken()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] tokenData = new byte[32];
                rng.GetBytes(tokenData);
                return Convert.ToBase64String(tokenData);
            }
        }
    }

    public class EmailService : IEmailService
    {
        private readonly string _smtpServer = "smtp.gmail.com"; // From config
        private readonly int _smtpPort = 587;
        private readonly string _smtpUsername = "your-email@gmail.com"; // From config
        private readonly string _smtpPassword = "your-app-password"; // From config

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                using (var client = new System.Net.Mail.SmtpClient(_smtpServer, _smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new System.Net.NetworkCredential(_smtpUsername, _smtpPassword);

                    var message = new System.Net.Mail.MailMessage
                    {
                        From = new System.Net.Mail.MailAddress(_smtpUsername, "RJCode System"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };
                    message.To.Add(to);

                    await client.SendMailAsync(message);
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                System.Diagnostics.Debug.WriteLine($"Email send failed: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendPasswordResetEmailAsync(string to, string resetToken)
        {
            string body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);'>
                        <div style='background: white; padding: 40px; border-radius: 10px;'>
                            <div style='text-align: center; margin-bottom: 30px;'>
                                <h1 style='color: #667eea;'>RJ CODE</h1>
                            </div>
                            <h2 style='color: #333;'>Hi Rogher Rice!</h2>
                            <p style='color: #666; line-height: 1.6;'>
                                We received a request to reset the password for your user account 
                                <strong>admin</strong>, your verification code is:
                            </p>
                            <div style='background: #1a1a3e; color: white; padding: 20px; text-align: center; 
                                        font-size: 24px; font-weight: bold; letter-spacing: 3px; margin: 30px 0;'>
                                {resetToken}
                            </div>
                            <p style='color: #666; line-height: 1.6;'>
                                If you have any questions, please contact us through our support channels; 
                                we're always happy to help.
                            </p>
                            <p style='color: #666; margin-top: 30px;'>Best regards,<br>The RJCode Team</p>
                        </div>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(to, "RJCode Verification code", body);
        }

        public async Task<bool> SendWelcomeEmailAsync(string to, string username)
        {
            string body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <h2>Welcome to RJCode, {username}!</h2>
                        <p>Your account has been successfully created.</p>
                        <p>You can now log in to the system using your credentials.</p>
                        <p>Best regards,<br>The RJCode Team</p>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(to, "Welcome to RJCode", body);
        }
    }

    public class ValidationService : IValidationService
    {
        public ValidationResult ValidateUser(CreateUserRequest request)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(request.Username))
                result.AddError("Username is required");
            else if (request.Username.Length < 3)
                result.AddError("Username must be at least 3 characters");

            if (string.IsNullOrWhiteSpace(request.Email))
                result.AddError("Email is required");
            else if (!IsValidEmail(request.Email))
                result.AddError("Invalid email format");

            if (string.IsNullOrWhiteSpace(request.Password))
                result.AddError("Password is required");
            else if (!IsStrongPassword(request.Password))
                result.AddError("Password must be at least 8 characters with uppercase, lowercase, and number");

            if (string.IsNullOrWhiteSpace(request.FullName))
                result.AddError("Full name is required");

            return result;
        }

        public ValidationResult ValidateProduct(ProductDto product)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(product.ProductName))
                result.AddError("Product name is required");

            if (string.IsNullOrWhiteSpace(product.Description))
                result.AddError("Package description is required");

            if (product.UnitPrice <= 0)
                result.AddError("Unit price must be greater than zero");

            if (product.Stock < 0)
                result.AddError("Stock cannot be negative");

            return result;
        }

        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpperCase = password.Any(char.IsUpper);
            bool hasLowerCase = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);

            return hasUpperCase && hasLowerCase && hasDigit;
        }
    }

    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;
        private readonly IValidationService _validationService;
        private readonly IEmailService _emailService;

        public UserService(
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService,
            IValidationService validationService,
            IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _encryptionService = encryptionService;
            _validationService = validationService;
            _emailService = emailService;
        }

        public async Task<OperationResult> CreateUserAsync(CreateUserRequest request)
        {
            try
            {
                // Validate
                var validation = _validationService.ValidateUser(request);
                if (!validation.IsValid)
                {
                    return OperationResult.FailureResult(string.Join(", ", validation.Errors));
                }

                // Check if username exists
                var existingUser = await _unitOfWork.Users.GetByUsernameAsync(request.Username);
                if (existingUser != null)
                {
                    return OperationResult.FailureResult("Username already exists");
                }

                // Check if email exists
                existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return OperationResult.FailureResult("Email already exists");
                }

                // Create user
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = _encryptionService.HashPassword(request.Password),
                    FullName = request.FullName,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // Assign roles
                if (request.RoleIds != null && request.RoleIds.Any())
                {
                    foreach (var roleId in request.RoleIds)
                    {
                        var userRole = new UserRole
                        {
                            UserId = user.Id,
                            RoleId = roleId,
                            IsActive = true,
                            CreatedAt = DateTime.Now
                        };
                        await _unitOfWork.SaveChangesAsync();
                    }
                }

                // Send welcome email
                await _emailService.SendWelcomeEmailAsync(user.Email, user.Username);

                return OperationResult.SuccessResult("User created successfully", user.Id);
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Failed to create user: {ex.Message}");
            }
        }

        public async Task<OperationResult> UpdateUserAsync(UpdateUserRequest request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(request.Id);
                if (user == null)
                {
                    return OperationResult.FailureResult("User not found");
                }

                user.Email = request.Email;
                user.FullName = request.FullName;
                user.UpdatedAt = DateTime.Now;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return OperationResult.SuccessResult("User updated successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Failed to update user: {ex.Message}");
            }
        }

        public async Task<OperationResult> DeleteUserAsync(int userId)
        {
            try
            {
                var result = await _unitOfWork.Users.DeleteAsync(userId);
                if (!result)
                {
                    return OperationResult.FailureResult("User not found");
                }

                await _unitOfWork.SaveChangesAsync();
                return OperationResult.SuccessResult("User deleted successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Failed to delete user: {ex.Message}");
            }
        }

        public async Task<UserDto> GetUserByIdAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return null;

            var roles = await _unitOfWork.Roles.GetRolesByUserIdAsync(userId);

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                ProfileImagePath = user.ProfileImagePath,
                LastLogin = user.LastLogin,
                Roles = roles.Select(r => r.RoleName).ToList()
            };
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _unitOfWork.Roles.GetRolesByUserIdAsync(user.Id);
                userDtos.Add(new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName,
                    ProfileImagePath = user.ProfileImagePath,
                    LastLogin = user.LastLogin,
                    Roles = roles.Select(r => r.RoleName).ToList()
                });
            }

            return userDtos;
        }

        public async Task<OperationResult> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null)
                {
                    return OperationResult.FailureResult("User not found");
                }

                if (!_encryptionService.VerifyPassword(currentPassword, user.PasswordHash))
                {
                    return OperationResult.FailureResult("Current password is incorrect");
                }

                if (!_validationService.IsStrongPassword(newPassword))
                {
                    return OperationResult.FailureResult("New password does not meet strength requirements");
                }

                user.PasswordHash = _encryptionService.HashPassword(newPassword);
                user.UpdatedAt = DateTime.Now;

                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return OperationResult.SuccessResult("Password changed successfully");
            }
            catch (Exception ex)
            {
                return OperationResult.FailureResult($"Failed to change password: {ex.Message}");
            }
        }

        public async Task<bool> HasPermissionAsync(int userId, string permission)
        {
            return await _unitOfWork.Permissions.UserHasPermissionAsync(userId, permission);
        }
    }