using System.Net;
using System.Text;
using System.Text.Json;
using InvoiceFlow.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace InvoiceFlow.Test
{
    public class ApprovalEndpointIntegrationTests : IAsyncLifetime
    {
        private HttpClient? _httpClient;
        private WebApplicationFactory<Program>? _factory;

        private string? _token;

        public async Task InitializeAsync()
        {
            _factory = new WebApplicationFactory<Program>();
            _httpClient = _factory.CreateClient();

            // Get token for authenticated requests
            var loginRequest = new { email = "admin@example.com", password = "AdminPass123" };
            var loginContent = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            var loginResponse = await _httpClient.PostAsync("/api/auth/login", loginContent);
            var loginBody = await loginResponse.Content.ReadAsStringAsync();
            var loginResult = JsonSerializer.Deserialize<JsonElement>(loginBody);

            if (loginResult.TryGetProperty("token", out var tokenElement))
            {
                _token = tokenElement.GetString();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
            }
        }

        public Task DisposeAsync()
        {
            _httpClient?.Dispose();
            _factory?.Dispose();
            return Task.CompletedTask;
        }

        #region Normal Vendor Integration Tests

        [Fact]
        public async Task POST_DetermineApprovers_InvoiceUnder1000_Normal_Returns200WithManagerOnly()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 500, IsPreferredVendor = false };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var approvers = result.GetProperty("approvers").EnumerateArray()
                .Select(x => x.GetString())
                .ToList();

            Assert.Single(approvers);
            Assert.Contains("Manager", approvers);
        }

        [Fact]
        public async Task POST_DetermineApprovers_Invoice1000To9999_Normal_Returns200WithManagerAndDirector()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 5000, IsPreferredVendor = false };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var approvers = result.GetProperty("approvers").EnumerateArray()
                .Select(x => x.GetString())
                .ToList();

            Assert.Equal(2, approvers.Count);
            Assert.Contains("Manager", approvers);
            Assert.Contains("Director", approvers);
        }

        [Fact]
        public async Task POST_DetermineApprovers_Invoice10000Plus_Normal_Returns200WithAllThree()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 15000, IsPreferredVendor = false };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var approvers = result.GetProperty("approvers").EnumerateArray()
                .Select(x => x.GetString())
                .ToList();

            Assert.Equal(3, approvers.Count);
            Assert.Contains("Manager", approvers);
            Assert.Contains("Director", approvers);
            Assert.Contains("VP", approvers);
        }

        #endregion

        #region Preferred Vendor Integration Tests

        [Fact]
        public async Task POST_DetermineApprovers_InvoiceUnder1000_PreferredVendor_Returns200Empty()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 500, IsPreferredVendor = true };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var approvers = result.GetProperty("approvers").EnumerateArray()
                .Select(x => x.GetString())
                .ToList();

            Assert.Empty(approvers);
        }
        [Fact]
        public async Task POST_DetermineApprovers_Invoice1000To9999_PreferredVendor_Returns200WithDirectorOnly()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 5000, IsPreferredVendor = true };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var approvers = result.GetProperty("approvers").EnumerateArray()
                .Select(x => x.GetString())
                .ToList();

            Assert.Single(approvers);
            Assert.Contains("Director", approvers);
        }

        [Fact]
        public async Task POST_DetermineApprovers_Invoice10000Plus_PreferredVendor_Returns200WithDirectorAndVP()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 15000, IsPreferredVendor = true };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var approvers = result.GetProperty("approvers").EnumerateArray()
                .Select(x => x.GetString())
                .ToList();

            Assert.Equal(2, approvers.Count);
            Assert.Contains("Director", approvers);
            Assert.Contains("VP", approvers);
        }

        #endregion

        #region Response Format Tests

        [Fact]
        public async Task POST_DetermineApprovers_ReturnsValidJsonResponse()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 5000, IsPreferredVendor = false };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrEmpty(responseBody), "Response body should not be empty");
            Assert.Contains("approvers", responseBody);

            // Verify it can be parsed as JSON
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            Assert.True(result.TryGetProperty("approvers", out var approversProperty));
            Assert.Equal(JsonValueKind.Array, approversProperty.ValueKind);
        }

        [Fact]
        public async Task POST_DetermineApprovers_ReturnsCorrectContentType()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 5000, IsPreferredVendor = false };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(response.Content.Headers.ContentType);
            Assert.Contains("application/json", response.Content.Headers.ContentType?.ToString() ?? "");
        }

        #endregion

        #region Error Handling Tests

        [Fact]
        public async Task POST_DetermineApprovers_InvalidJson_Returns400BadRequest()
        {
            // Arrange - Send invalid JSON
            var invalidContent = new StringContent(
                "{ invalid json }",
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", invalidContent);

            // Assert - Invalid JSON should result in an error status
            Assert.True((int)response.StatusCode >= 400,
                $"Expected error status (>=400), got {response.StatusCode}");
        }

        [Fact]
        public async Task POST_DetermineApprovers_NegativeAmount_Returns400BadRequest()
        {
            // Arrange - Send negative amount
            var invoice = new InvoiceRequest { Amount = -500, IsPreferredVendor = false };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices/determine-approvers", content);

            // Assert - Negative amount should be rejected
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #endregion
    }
}
