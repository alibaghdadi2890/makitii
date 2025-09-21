using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Application.Features.Users.DTOs;
using Makitii.Domain.Common;
using Makitii.Domain.Entities;
using System.Security.Cryptography;

namespace Makitii.Application.Features.Users.Services
{
    public class PhoneVerificationService : IPhoneVerificationService
    {
        private readonly IPhoneVerificationRepository _phoneVerificationRepository;
        private readonly ISmsService _smsService;
        private readonly ILogger<PhoneVerificationService> _logger;

        public PhoneVerificationService(
            IPhoneVerificationRepository phoneVerificationRepository,
            ISmsService smsService,
            ILogger<PhoneVerificationService> logger)
        {
            _phoneVerificationRepository = phoneVerificationRepository;
            _smsService = smsService;
            _logger = logger;
        }

        public async Task<Result<PhoneVerificationResponse>> SendVerificationCodeAsync(string phoneNumber, Guid? userId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Sending verification code to phone number: {PhoneNumber}", phoneNumber);

                // Validate phone number format
                var validationResult = await _smsService.IsValidPhoneNumberAsync(phoneNumber, cancellationToken);
                if (!validationResult.IsSuccess || !validationResult.Value)
                {
                    return Result<PhoneVerificationResponse>.Failure("Invalid phone number format");
                }

                // Check for existing active token
                var existingToken = await _phoneVerificationRepository.GetActiveTokenAsync(phoneNumber, cancellationToken);
                if (existingToken != null)
                {
                    // If token was created less than 1 minute ago, don't send another one
                    if (DateTime.UtcNow.Subtract(existingToken.CreatedAt).TotalMinutes < 1)
                    {
                        return Result<PhoneVerificationResponse>.Failure("Please wait before requesting another verification code");
                    }

                    // Delete the existing token
                    await _phoneVerificationRepository.DeleteTokenAsync(existingToken.Id, cancellationToken);
                }

                // Generate verification code
                var verificationCode = GenerateVerificationCode();

                // Create new token
                var token = new PhoneVerificationToken
                {
                    UserId = userId,
                    PhoneNumber = phoneNumber,
                    VerificationCode = verificationCode,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(10), // 10 minutes expiry
                    Attempts = 0,
                    MaxAttempts = 3
                };

                await _phoneVerificationRepository.CreateTokenAsync(token, cancellationToken);

                // Send SMS
                var smsResult = await _smsService.SendVerificationCodeAsync(phoneNumber, verificationCode, cancellationToken);
                if (!smsResult.IsSuccess)
                {
                    _logger.LogError("Failed to send SMS to {PhoneNumber}: {Error}", phoneNumber, smsResult.Error);
                    return Result<PhoneVerificationResponse>.Failure($"Failed to send verification code: {smsResult.Error}");
                }

                _logger.LogInformation("Verification code sent successfully to {PhoneNumber}", phoneNumber);

                var response = new PhoneVerificationResponse
                {
                    PhoneNumber = phoneNumber,
                    CodeSent = true,
                    ExpiresAt = token.ExpiresAt,
                    Message = "Verification code sent successfully"
                };

                return Result<PhoneVerificationResponse>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending verification code to {PhoneNumber}", phoneNumber);
                return Result<PhoneVerificationResponse>.Failure($"Failed to send verification code: {ex.Message}");
            }
        }

        public async Task<Result<bool>> VerifyPhoneCodeAsync(string phoneNumber, string verificationCode, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Verifying phone code for {PhoneNumber}", phoneNumber);

                var token = await _phoneVerificationRepository.GetActiveTokenAsync(phoneNumber, cancellationToken);
                if (token == null)
                {
                    return Result<bool>.Failure("No verification code found for this phone number");
                }

                if (token.IsExpired)
                {
                    await _phoneVerificationRepository.DeleteTokenAsync(token.Id, cancellationToken);
                    return Result<bool>.Failure("Verification code has expired");
                }

                if (!token.CanAttempt)
                {
                    await _phoneVerificationRepository.DeleteTokenAsync(token.Id, cancellationToken);
                    return Result<bool>.Failure("Maximum verification attempts exceeded");
                }

                // Increment attempts
                token.Attempts++;

                if (token.VerificationCode != verificationCode)
                {
                    await _phoneVerificationRepository.UpdateTokenAsync(token, cancellationToken);
                    
                    var remainingAttempts = token.MaxAttempts - token.Attempts;
                    if (remainingAttempts > 0)
                    {
                        return Result<bool>.Failure($"Invalid verification code. {remainingAttempts} attempts remaining");
                    }
                    else
                    {
                        await _phoneVerificationRepository.DeleteTokenAsync(token.Id, cancellationToken);
                        return Result<bool>.Failure("Invalid verification code. Maximum attempts exceeded");
                    }
                }

                // Code is correct - mark as verified
                token.IsVerified = true;
                token.VerifiedAt = DateTime.UtcNow;
                await _phoneVerificationRepository.UpdateTokenAsync(token, cancellationToken);

                _logger.LogInformation("Phone number {PhoneNumber} verified successfully", phoneNumber);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying phone code for {PhoneNumber}", phoneNumber);
                return Result<bool>.Failure($"Failed to verify phone code: {ex.Message}");
            }
        }

        public async Task<Result<bool>> IsPhoneNumberVerifiedAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            try
            {
                var token = await _phoneVerificationRepository.GetActiveTokenAsync(phoneNumber, cancellationToken);
                var isVerified = token != null && token.IsVerified;
                
                return Result<bool>.Success(isVerified);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking phone verification status for {PhoneNumber}", phoneNumber);
                return Result<bool>.Failure($"Failed to check verification status: {ex.Message}");
            }
        }

        public async Task<Result> CleanupExpiredTokensAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var deletedCount = await _phoneVerificationRepository.DeleteExpiredTokensAsync(cancellationToken);
                _logger.LogInformation("Cleaned up {Count} expired phone verification tokens", deletedCount);
                
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired phone verification tokens");
                return Result.Failure($"Failed to cleanup expired tokens: {ex.Message}");
            }
        }

        private static string GenerateVerificationCode()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            
            // Convert to 6-digit code
            var code = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 1000000;
            return code.ToString("D6");
        }
    }
}