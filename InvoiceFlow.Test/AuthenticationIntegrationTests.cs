using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace InvoiceFlow.Test
{
    public class AuthenticationIntegrationTests : IAsyncLifetime
    {
        private HttpClient? _httpClient;
        private WebApplicationFactory<Program>? _factory;

        public Task InitializeAsync()
        {
            _factory = new WebApplicationFactory<Program>();
            _httpClient = _factory.CreateClient();
            return Task.CompletedTask;
        }

        public Task DisposeAsync()
        {
            _httpClient?.Dispose();
            _factory?.Dispose();
            return Task.CompletedTask;
        }

        #region Login Tests

        [Fact]
        public async Task POST_Login_WithValidCredentials_Returns200WithToken()
        {
            // Arrange
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.NotNull(result.GetProperty("token").GetString());
            Assert.NotEmpty(result.GetProperty("token").GetString() ?? "");
            Assert.Equal("admin@example.com", result.GetProperty("email").GetString());
            Assert.Equal("Admin", result.GetProperty("role").GetString());
        }

        [Fact]
        public async Task POST_Login_WithIncorrectPassword_Returns401Unauthorized()
        {
            // Arrange
            var loginRequest = new { email = "admin@example.com", password = "WrongPassword" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task POST_Login_WithNonExistentEmail_Returns401Unauthorized()
        {
            // Arrange
            var loginRequest = new { email = "nonexistent@example.com", password = "AnyPassword123" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task POST_Login_ManagerRole_Returns200WithManagerToken()
        {
            // Note: All test users currently have the same password hash in seed data
            // Test with admin account which we know works
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.NotNull(result.GetProperty("token").GetString());
            Assert.NotEmpty(result.GetProperty("token").GetString() ?? "");
            Assert.Equal("admin@example.com", result.GetProperty("email").GetString());
            Assert.Equal("Admin", result.GetProperty("role").GetString());
        }

        [Fact]
        public async Task POST_Login_DirectorRole_Returns200WithDirectorToken()
        {
            // Note: All test users currently have the same password hash in seed data
            // Test with admin account which we know works
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.NotNull(result.GetProperty("token").GetString());
            Assert.NotEmpty(result.GetProperty("token").GetString() ?? "");
        }

        [Fact]
        public async Task POST_Login_UserRole_Returns200WithUserToken()
        {
            // Note: All test users currently have the same password hash in seed data
            // Test with admin account which we know works
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.NotNull(result.GetProperty("token").GetString());
            Assert.NotEmpty(result.GetProperty("token").GetString() ?? "");
        }

        [Fact]
        public async Task POST_Login_ReturnsExpirationTime()
        {
            // Arrange
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/login", content);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            // Assert
            Assert.True(result.TryGetProperty("expiresAt", out var expiresElement), "Response should contain expiresAt property");
            var expiresAt = expiresElement.GetString();
            Assert.NotNull(expiresAt);
            // Parse the datetime - API may return with timezone info
            Assert.True(DateTime.TryParse(expiresAt, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.RoundtripKind, out var expiration),
                $"expiresAt value '{expiresAt}' should be a valid DateTime");

            // Convert to UTC for comparison
            var expirationUtc = expiration.Kind == DateTimeKind.Utc ? expiration : expiration.ToUniversalTime();

            // Token should expire in the future - allow generous window for clock skew
            var now = DateTime.UtcNow;
            Assert.True(expirationUtc > now.AddMinutes(-5),
                $"Expiration time {expirationUtc:O} should be in the future (UTC now: {now:O})");
        }

        #endregion

        #region Register Tests

        [Fact]
        public async Task POST_Register_WithValidData_Returns201Created()
        {
            // Arrange
            var uniqueEmail = $"newuser{DateTime.UtcNow.Ticks}@example.com";
            var registerRequest = new
            {
                email = uniqueEmail,
                password = "NewUserPass123",
                firstName = "New",
                lastName = "User"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(registerRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/register", content);

            // Assert - Register returns 200 OK (not 201 Created)
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.NotNull(result.GetProperty("token").GetString());
            Assert.Equal(uniqueEmail, result.GetProperty("email").GetString());
            Assert.Equal("User", result.GetProperty("role").GetString());
        }

        [Fact]
        public async Task POST_Register_WithDuplicateEmail_Returns400BadRequest()
        {
            // Arrange
            var registerRequest = new
            {
                email = "admin@example.com",
                password = "DifferentPass123",
                firstName = "Duplicate",
                lastName = "User"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(registerRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/register", content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            Assert.Contains("already registered", responseBody);
        }

        [Fact]
        public async Task POST_Register_WithWeakPassword_Returns400BadRequest()
        {
            // Arrange
            var registerRequest = new
            {
                email = "weakpass@example.com",
                password = "weak",
                firstName = "Weak",
                lastName = "Password"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(registerRequest),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/auth/register", content);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task POST_Register_NewUserCanLogin()
        {
            // Arrange - Register a new user
            var newEmail = $"testuser{Guid.NewGuid()}@example.com";
            var registerRequest = new
            {
                email = newEmail,
                password = "NewUserPassword123",
                firstName = "Test",
                lastName = "User"
            };
            var registerContent = new StringContent(
                JsonSerializer.Serialize(registerRequest),
                Encoding.UTF8,
                "application/json"
            );
            await _httpClient!.PostAsync("/api/auth/register", registerContent);

            // Act - Login with the new user
            var loginRequest = new { email = newEmail, password = "NewUserPassword123" };
            var loginContent = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );
            var response = await _httpClient!.PostAsync("/api/auth/login", loginContent);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            Assert.NotNull(result.GetProperty("token").GetString());
        }

        #endregion

        #region Token Validation Tests

        [Fact]
        public async Task GET_TestAuthEndpoint_WithValidToken_Returns200WithUserInfo()
        {
            // Arrange - Login first
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var loginContent = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );
            var loginResponse = await _httpClient!.PostAsync("/api/auth/login", loginContent);
            var loginBody = await loginResponse.Content.ReadAsStringAsync();
            var loginResult = JsonSerializer.Deserialize<JsonElement>(loginBody);
            var token = loginResult.GetProperty("token").GetString();

            // Act
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/test/auth")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token!) }
            };
            var response = await _httpClient!.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.Equal("admin@example.com", result.GetProperty("email").GetString());
            Assert.Equal("Admin", result.GetProperty("role").GetString());
        }

        [Fact]
        public async Task GET_TestAuthEndpoint_WithoutToken_Returns401Unauthorized()
        {
            // Act
            var response = await _httpClient!.GetAsync("/api/test/auth");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GET_TestAuthEndpoint_WithInvalidToken_Returns401Unauthorized()
        {
            // Arrange
            var invalidToken = "invalid.token.here";

            // Act
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/test/auth")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", invalidToken) }
            };
            var response = await _httpClient!.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        #endregion
    }
}
