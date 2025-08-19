using System.Text;
using Backend.Abstract;
using Backend.DTOs;
using Backend.Entities;
using Backend.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IRefreshTokenRepository refreshTokenRepository,
            IEmailService emailService,
            IJwtService jwtService,
            IConfiguration configuration,
            ILogger<AuthService> logger
        )
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _refreshTokenRepository = refreshTokenRepository ?? throw new ArgumentNullException(nameof(refreshTokenRepository));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
            _jwtService = jwtService ?? throw new ArgumentNullException(nameof(jwtService));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Registers a new agent
        /// </summary>
        public async Task<Result<SignUpResult>> SignUpAsync(SignUpDTO dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null) return Result<SignUpResult>.Error("An agent with this email already exists");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                AgentCode = !string.IsNullOrWhiteSpace(dto.AgentCode) ? dto.AgentCode
                            : (string.IsNullOrWhiteSpace(dto.FullName) ? "X" : dto.FullName.Substring(0, 1).ToUpper()),
                EmailConfirmed = false
            };

            // Exceptions bubble up to global middleware handler
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result<SignUpResult>.Error("Registration failed", errors);
            }

            await _userManager.AddToRoleAsync(user, "Agent");
            _logger.LogInformation("New agent account created for {Email}", dto.Email);

            var emailConfirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(emailConfirmationToken));

            var frontendUrl = _configuration["Frontend:BaseUrl"] ?? "http://localhost:5173";
            var confirmationLink = $"{frontendUrl}/confirm-email?userId={user.Id}&token={encodedToken}";

            try
            {
                await _emailService.SendEmailConfirmationAsync(user.Email, user.FullName ?? "Agent", confirmationLink);
                _logger.LogInformation("Registration completed successfully for agent {Email}", user.Email);

                return Result<SignUpResult>.Success(new SignUpResult
                {
                    UserId = user.Id.ToString(),
                    Email = user.Email,
                    AgentCode = user.AgentCode,
                    RequiresEmailConfirmation = true
                },
                "Registration successful! Please check your email to confirm your account.");
            }
            catch (Exception ex)
            {
                // If mail fails, clean up user and return error
                await _userManager.DeleteAsync(user);
                _logger.LogWarning(ex, "Failed to send confirmation email to {Email}", user.Email);
                return Result<SignUpResult>.Error("Registration failed - could not send confirmation email. Please try again.");
            }
        }

        /// <summary>
        /// Confirms agent email
        /// </summary>
        public async Task<Result<AuthenticationResult>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Email confirmation failed - User not found: {UserId}", userId);
                return Result<AuthenticationResult>.Error("Invalid confirmation link");
            }

            if (user.EmailConfirmed)
            {
                _logger.LogInformation("User {Email} already confirmed", user.Email);
                return Result<AuthenticationResult>.Error("Email already confirmed");
            }

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                _logger.LogWarning("Email confirmation failed for {Email}: {Errors}", user.Email, string.Join(", ", errors));
                return Result<AuthenticationResult>.Error("Invalid or expired confirmation link", errors);
            }
            _logger.LogInformation("Email confirmed successfully for {Email}", user.Email);

            var jwtToken = await _jwtService.GenerateJwtTokenAsync(user);
            var refreshToken = await _jwtService.GenerateRefreshTokenAsync(user);

            try
            {
                await _emailService.SendWelcomeEmailAsync(user.Email!, user.FullName ?? "Agent", user.AgentCode ?? "");
                _logger.LogInformation("Welcome email sent to {Email}", user.Email);
            }
            catch (Exception ex)
            {
                // Log but don't fail the confirmation - user is already confirmed
                _logger.LogWarning(ex, "Failed to send welcome email to {Email}, but confirmation succeeded", user.Email);
            }

            return Result<AuthenticationResult>.Success(new AuthenticationResult
            {
                AccessToken = jwtToken,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                User = new UserInfo
                {
                    Id = user.Id.ToString(),
                    Email = user.Email!,
                    FullName = user.FullName,
                    AgentCode = user.AgentCode,
                    EmailConfirmed = user.EmailConfirmed
                },
            },
            "Email confirmed successfully! You are now logged in.");
        }

        /// <summary>
        /// Authenticates and logs in agent
        /// </summary>
        public async Task<Result<AuthenticationResult>> LoginAsync(LoginDTO dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed - User not found: {Email}", dto.Email);
                return Result<AuthenticationResult>.Error("Invalid email or password");
            }

            if (!user.EmailConfirmed)
            {
                _logger.LogWarning("Login failed - Email not confirmed: {Email}", dto.Email);
                return Result<AuthenticationResult>.Error("Please confirm your email before logging in");
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                _logger.LogWarning("Login failed - Account locked: {Email}", dto.Email);
                return Result<AuthenticationResult>.Error("Account is temporarily locked due to too many failed attempts");
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
            {
                _logger.LogWarning("Login failed - Invalid password: {Email}", dto.Email);
                await _userManager.AccessFailedAsync(user);
                return Result<AuthenticationResult>.Error("Invalid email or password");
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            var jwtToken = await _jwtService.GenerateJwtTokenAsync(user);
            var refreshToken = await _jwtService.GenerateRefreshTokenAsync(user);

            return Result<AuthenticationResult>.Success(new AuthenticationResult
            {
                AccessToken = jwtToken,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                User = new UserInfo
                {
                    Id = user.Id.ToString(),
                    Email = user.Email!,
                    FullName = user.FullName,
                    AgentCode = user.AgentCode,
                    EmailConfirmed = user.EmailConfirmed
                },
            },
            $"Login successful! Welcome back, agent {user.FullName}.");
        }

        /// <summary>
        /// Refreshes access and refresh tokens
        /// </summary>
        public async Task<Result<TokenRefreshResult>> RefreshTokenAsync(RefreshTokenDTO dto)
        {
            var result = await _jwtService.RefreshTokenAsync(dto.RefreshToken);

            return Result<TokenRefreshResult>.Success(new TokenRefreshResult
            {
                AccessToken = result.accessToken,
                RefreshToken = result.refreshToken.Token,
                ExpiresAt = result.refreshToken.ExpiresAt,
            },
            "Tokens refreshed successfully");
        }

        /// <summary>
        /// Removes all tokens for a user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<Result<LogoutResult>> LogoutAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Logout attempted for non-existent user {UserId}", userId);
                return Result<LogoutResult>.Error("User not found");
            }

            var activeTokens = await _refreshTokenRepository.GetActiveTokensByUserIdAsync(userId);
            foreach (var token in activeTokens)
            {
                await _refreshTokenRepository.RevokeTokenAsync(token.Token);
            }

            _logger.LogInformation("Agent {Email} logged out successfully - {TokenCount} tokens revoked", user.Email, activeTokens.Count);

            return Result<LogoutResult>.Success(new LogoutResult
            {
                LoggedOutAt = DateTime.UtcNow
            },
            "Logged out successfully");
        }

    }
}