using System.Net;
using System.Text;
using System.Text.Json;
using InvoiceFlow.Models.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;

namespace InvoiceFlow.Test
{
    public class InvoiceCrudIntegrationTests : IAsyncLifetime
    {
        private HttpClient? _httpClient;
        private WebApplicationFactory<Program>? _factory;
        private string? _authToken;
        private const string TestEmail = "admin@example.com";
        private const string TestPassword = "AdminPass123";

        public async Task InitializeAsync()
        {
            _factory = new WebApplicationFactory<Program>();
            _httpClient = _factory.CreateClient();
            await LoginAsync();
        }

        private async Task LoginAsync()
        {
            var loginRequest = new { email = TestEmail, password = TestPassword };
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient!.PostAsync("/api/auth/login", content);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            _authToken = result.GetProperty("token").GetString();

            Assert.NotNull(_authToken);
        }

        public Task DisposeAsync()
        {
            _httpClient?.Dispose();
            _factory?.Dispose();
            return Task.CompletedTask;
        }

        private async Task<int> CreateTestInvoiceAsync(string invoiceNumberBase, decimal amount)
        {
            var invoiceNumber = $"{invoiceNumberBase}-{DateTime.UtcNow.Ticks}";
            var invoice = new CreateInvoiceRequest
            {
                InvoiceNumber = invoiceNumber,
                Amount = amount,
                VendorName = "Test Vendor",
                IsPreferredVendor = false,
                Description = "Test invoice"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/invoices")
            {
                Content = content,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(request);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            if (!result.TryGetProperty("id", out var idElement))
            {
                throw new Exception($"Create response missing id. Response: {responseBody}");
            }

            return idElement.GetInt32();
        }

        #region Create Invoice Tests

        [Fact]
        public async Task POST_CreateInvoice_WithValidData_Returns201Created()
        {
            // Arrange
            var uniqueInvoiceNumber = $"INV-TEST-{DateTime.UtcNow.Ticks}";
            var invoice = new CreateInvoiceRequest
            {
                InvoiceNumber = uniqueInvoiceNumber,
                Amount = 5000,
                VendorName = "Test Vendor",
                IsPreferredVendor = false,
                Description = "Test invoice"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/invoices")
            {
                Content = content,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            // Assert
            if (response.StatusCode != HttpStatusCode.Created)
            {
                Assert.Fail($"Expected 201 Created, got {response.StatusCode}. Response: {responseBody}. Token: {_authToken}");
            }

            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.Equal(uniqueInvoiceNumber, result.GetProperty("invoiceNumber").GetString());
            Assert.Equal((double)invoice.Amount, result.GetProperty("amount").GetDouble());
            Assert.Equal(invoice.VendorName, result.GetProperty("vendorName").GetString());
            Assert.Equal("Pending", result.GetProperty("status").GetString());
        }

        [Fact]
        public async Task POST_CreateInvoice_WithoutAuth_Returns401Unauthorized()
        {
            // Arrange
            var invoice = new CreateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-002",
                Amount = 3000,
                VendorName = "Test Vendor",
                IsPreferredVendor = false,
                Description = "Test invoice"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PostAsync("/api/invoices", content);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task POST_CreateInvoice_WithNegativeAmount_Returns400BadRequest()
        {
            // Arrange
            var invoice = new CreateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-003",
                Amount = -1000,
                VendorName = "Test Vendor",
                IsPreferredVendor = false,
                Description = "Test invoice"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/invoices")
            {
                Content = content,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #endregion

        #region Get Invoice Tests

        [Fact]
        public async Task GET_GetAllInvoices_WithAuth_Returns200WithList()
        {
            // Arrange - Create an invoice first
            var invoice = new CreateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-004",
                Amount = 2000,
                VendorName = "Test Vendor",
                IsPreferredVendor = false,
                Description = "Test invoice"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );
            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/invoices")
            {
                Content = content,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            await _httpClient!.SendAsync(createRequest);

            // Act - Get all invoices
            var getRequest = new HttpRequestMessage(HttpMethod.Get, "/api/invoices")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(getRequest);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.True(result.ValueKind == JsonValueKind.Array);
            Assert.True(result.GetArrayLength() > 0);
        }

        [Fact]
        public async Task GET_GetInvoiceById_WithValidId_Returns200WithInvoice()
        {
            // Arrange - Create an invoice first
            var invoiceId = await CreateTestInvoiceAsync("INV-TEST-GET", 7500);

            // Act - Get invoice by ID
            var getRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/invoices/{invoiceId}")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(getRequest);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            Assert.Equal(invoiceId, result.GetProperty("id").GetInt32());
        }

        [Fact]
        public async Task GET_GetInvoiceById_WithInvalidId_Returns404NotFound()
        {
            // Act
            var getRequest = new HttpRequestMessage(HttpMethod.Get, "/api/invoices/99999")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(getRequest);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GET_GetInvoiceById_WithoutAuth_Returns401Unauthorized()
        {
            // Act
            var response = await _httpClient!.GetAsync("/api/invoices/1");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        #endregion

        #region Update Invoice Tests

        [Fact]
        public async Task PUT_UpdateInvoice_WithValidData_Returns200Updated()
        {
            // Arrange - Create an invoice first
            var invoiceId = await CreateTestInvoiceAsync("INV-TEST-PUT", 4000);

            // Update the invoice
            var updatedInvoice = new UpdateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-PUT-UPDATED",
                Amount = 4500,
                VendorName = "Updated Vendor",
                IsPreferredVendor = true,
                Description = "Updated description"
            };
            var updateContent = new StringContent(
                JsonSerializer.Serialize(updatedInvoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/invoices/{invoiceId}")
            {
                Content = updateContent,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(updateRequest);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(responseBody))
            {
                Assert.Fail("Update response body is empty");
                return;
            }

            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);

            if (result.TryGetProperty("invoiceNumber", out var invoiceNumberElement))
            {
                Assert.Equal(updatedInvoice.InvoiceNumber, invoiceNumberElement.GetString());
            }

            if (result.TryGetProperty("amount", out var amountElement))
            {
                Assert.Equal((double)updatedInvoice.Amount, amountElement.GetDouble());
            }

            if (result.TryGetProperty("vendorName", out var vendorElement))
            {
                Assert.Equal(updatedInvoice.VendorName, vendorElement.GetString());
            }
        }

        [Fact]
        public async Task PUT_UpdateInvoice_WithInvalidId_Returns404NotFound()
        {
            // Arrange
            var updatedInvoice = new UpdateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-007",
                Amount = 5000,
                VendorName = "Vendor",
                IsPreferredVendor = false,
                Description = "Description"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(updatedInvoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var request = new HttpRequestMessage(HttpMethod.Put, "/api/invoices/99999")
            {
                Content = content,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PUT_UpdateInvoice_WithoutAuth_Returns401Unauthorized()
        {
            // Arrange
            var updatedInvoice = new UpdateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-008",
                Amount = 5000,
                VendorName = "Vendor",
                IsPreferredVendor = false,
                Description = "Description"
            };
            var content = new StringContent(
                JsonSerializer.Serialize(updatedInvoice),
                Encoding.UTF8,
                "application/json"
            );

            // Act
            var response = await _httpClient!.PutAsync("/api/invoices/1", content);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        #endregion

        #region Delete Invoice Tests

        [Fact]
        public async Task DELETE_DeleteInvoice_WithValidId_Returns204NoContent()
        {
            // Arrange - Create an invoice first
            var invoice = new CreateInvoiceRequest
            {
                InvoiceNumber = "INV-TEST-009",
                Amount = 1500,
                VendorName = "Test Vendor",
                IsPreferredVendor = false,
                Description = "Test invoice"
            };
            var createContent = new StringContent(
                JsonSerializer.Serialize(invoice),
                Encoding.UTF8,
                "application/json"
            );
            var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/invoices")
            {
                Content = createContent,
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var createResponse = await _httpClient!.SendAsync(createRequest);
            var createBody = await createResponse.Content.ReadAsStringAsync();
            var createdInvoice = JsonSerializer.Deserialize<JsonElement>(createBody);
            var invoiceId = createdInvoice.GetProperty("id").GetInt32();

            // Act - Delete invoice
            var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/invoices/{invoiceId}")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(deleteRequest);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            // Verify it's deleted
            var getRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/invoices/{invoiceId}")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var getResponse = await _httpClient!.SendAsync(getRequest);
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DELETE_DeleteInvoice_WithInvalidId_Returns404NotFound()
        {
            // Act
            var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, "/api/invoices/99999")
            {
                Headers = { Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken!) }
            };
            var response = await _httpClient!.SendAsync(deleteRequest);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DELETE_DeleteInvoice_WithoutAuth_Returns401Unauthorized()
        {
            // Act
            var response = await _httpClient!.DeleteAsync("/api/invoices/1");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        #endregion
    }
}
