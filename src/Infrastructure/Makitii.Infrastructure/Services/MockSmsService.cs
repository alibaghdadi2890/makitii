using Microsoft.Extensions.Logging;
using Makitii.Application.Common.Interfaces;
using Makitii.Domain.Common;
using System.Text.RegularExpressions;

namespace Makitii.Infrastructure.Services
{
    public class MockSmsService : ISmsService
    {
        private readonly ILogger<MockSmsService> _logger;

        public MockSmsService(ILogger<MockSmsService> logger)
        {
            _logger = logger;
        }

        public async Task<Result<SmsResponse>> SendVerificationCodeAsync(string phoneNumber, string verificationCode, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Mock SMS: Sending verification code {Code} to {PhoneNumber}", verificationCode, phoneNumber);

                // Simulate SMS sending delay
                await Task.Delay(500, cancellationToken);

                // For development purposes, log the verification code
                _logger.LogWarning("DEVELOPMENT ONLY - SMS Verification Code for {PhoneNumber}: {Code}", phoneNumber, verificationCode);

                var response = new SmsResponse
                {
                    Success = true,
                    MessageId = $"mock_{Guid.NewGuid():N}",
                    Message = "SMS sent successfully (mock)",
                    Cost = 0.05m
                };

                return Result<SmsResponse>.Success(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending mock SMS to {PhoneNumber}", phoneNumber);
                return Result<SmsResponse>.Failure($"Failed to send SMS: {ex.Message}");
            }
        }

        public async Task<Result<bool>> IsValidPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            try
            {
                await Task.CompletedTask;

                // Basic phone number validation
                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    return Result<bool>.Success(false);
                }

                // Remove all non-digit characters except + at the beginning
                var cleanedNumber = Regex.Replace(phoneNumber, @"[^\d+]", "");

                // Check if it starts with + and has 7-15 digits
                var isValid = Regex.IsMatch(cleanedNumber, @"^\+?[1-9]\d{6,14}$");

                _logger.LogDebug("Phone number validation for {PhoneNumber}: {IsValid}", phoneNumber, isValid);

                return Result<bool>.Success(isValid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating phone number {PhoneNumber}", phoneNumber);
                return Result<bool>.Failure($"Failed to validate phone number: {ex.Message}");
            }
        }
    }
}