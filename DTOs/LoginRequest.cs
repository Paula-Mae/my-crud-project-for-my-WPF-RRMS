using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ============================================================================
// APPLICATION LAYER - DTOs (Data Transfer Objects)
// ============================================================================

namespace RJCode.Application.DTOs
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public UserDto User { get; set; }
        public string Token { get; set; }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string ProfileImagePath { get; set; }
        public List<string> Roles { get; set; }
        public DateTime? LastLogin { get; set; }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public List<int> RoleIds { get; set; }
    }

    public class UpdateUserRequest
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public List<int> RoleIds { get; set; }
    }

    public class PasswordResetRequest
    {
        public string Email { get; set; }
    }

    public class PasswordResetConfirm
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int Stock { get; set; }
        public string SupplierName { get; set; }
        public string ProductState { get; set; }
    }

    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public static OperationResult SuccessResult(string message = "Operation successful", object data = null)
        {
            return new OperationResult { Success = true, Message = message, Data = data };
        }

        public static OperationResult FailureResult(string message)
        {
            return new OperationResult { Success = false, Message = message };
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; }

        public ValidationResult()
        {
            Errors = new List<string>();
            IsValid = true;
        }

        public void AddError(string error)
        {
            Errors.Add(error);
            IsValid = false;
        }
    }
}