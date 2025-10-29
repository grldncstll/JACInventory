using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JACInventorySystem.Application.DTO;
using JACInventorySystem.Domain.Entities;

namespace JACInventorySystem.Application.Interfaces
{
    public interface IAccountService
    {
        Task<PasswordResetResultDto?> CreatePasswordResetCodeAsync(string usernameOrEmail);
        Task<Guid?> VerifyResetCodeAsync(Guid resetId, string code);
        Task<bool> ResetPasswordAsync(Guid resetToken, string newPassword);
        bool VerifyPassword(User user, string password);

    }
}