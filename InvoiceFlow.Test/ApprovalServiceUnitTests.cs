using InvoiceFlow.Models;
using InvoiceFlow.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace InvoiceFlow.Test
{
    public class ApprovalServiceUnitTests
    {
        private readonly IApprovalService _approvalService;
        private readonly Mock<ILogger<ApprovalService>> _mockLogger;
        private readonly Mock<ILoggerFactory> _mockLoggerFactory;

        public ApprovalServiceUnitTests()
        {
            _mockLogger = new Mock<ILogger<ApprovalService>>();
            _mockLoggerFactory = new Mock<ILoggerFactory>();

            // Configurar el mock de ILoggerFactory
            _mockLoggerFactory
                .Setup(x => x.CreateLogger(It.IsAny<string>()))
                .Returns(_mockLogger.Object);

            _approvalService = new ApprovalService(_mockLogger.Object, _mockLoggerFactory.Object);
        }

        #region Normal Vendor Tests

        [Fact]
        public void DetermineApprovers_InvoiceUnder1000_Normal_ReturnsManagerOnly()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 500, IsPreferredVendor = false };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Single(approvers);
            Assert.Contains("Manager", approvers);
        }

        [Fact]
        public void DetermineApprovers_Invoice1000To9999_Normal_ReturnsManagerAndDirector()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 5000, IsPreferredVendor = false };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Equal(2, approvers.Count);
            Assert.Contains("Manager", approvers);
            Assert.Contains("Director", approvers);
        }

        [Fact]
        public void DetermineApprovers_Invoice10000Plus_Normal_ReturnsManagerDirectorVP()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 15000, IsPreferredVendor = false };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Equal(3, approvers.Count);
            Assert.Contains("Manager", approvers);
            Assert.Contains("Director", approvers);
            Assert.Contains("VP", approvers);
        }

        #endregion

        #region Preferred Vendor Tests

        [Fact]
        public void DetermineApprovers_InvoiceUnder1000_PreferredVendor_ReturnsEmptyApprovers()
        {
            // Arrange - For invoices < $1,000 with preferred vendor,
            // Manager is removed, resulting in an empty list
            var invoice = new InvoiceRequest { Amount = 500, IsPreferredVendor = true };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Empty(approvers);
        }

        [Fact]
        public void DetermineApprovers_Invoice1000To9999_PreferredVendor_ReturnsDirectorOnly()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 5000, IsPreferredVendor = true };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Single(approvers);
            Assert.Contains("Director", approvers);
            Assert.DoesNotContain("Manager", approvers);
        }

        [Fact]
        public void DetermineApprovers_Invoice10000Plus_PreferredVendor_ReturnsDirectorAndVP()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 15000, IsPreferredVendor = true };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Equal(2, approvers.Count);
            Assert.Contains("Director", approvers);
            Assert.Contains("VP", approvers);
            Assert.DoesNotContain("Manager", approvers);
        }

        #endregion

        #region Edge Cases

        [Fact]
        public void DetermineApprovers_InvoiceExactly1000_Normal_ReturnsManagerAndDirector()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 1000, IsPreferredVendor = false };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Equal(2, approvers.Count);
            Assert.Contains("Manager", approvers);
            Assert.Contains("Director", approvers);
        }

        [Fact]
        public void DetermineApprovers_InvoiceExactly10000_Normal_ReturnsAllThree()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 10000, IsPreferredVendor = false };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Equal(3, approvers.Count);
            Assert.Contains("Manager", approvers);
            Assert.Contains("Director", approvers);
            Assert.Contains("VP", approvers);
        }

        [Fact]
        public void DetermineApprovers_ZeroAmount_ReturnsManagerOnly()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = 0, IsPreferredVendor = false };

            // Act
            var approvers = _approvalService.DetermineApprovers(invoice);

            // Assert
            Assert.Single(approvers);
            Assert.Contains("Manager", approvers);
        }

        [Fact]
        public void DetermineApprovers_NegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            var invoice = new InvoiceRequest { Amount = -100, IsPreferredVendor = false };

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => _approvalService.DetermineApprovers(invoice));
            Assert.Contains("cannot be negative", exception.Message);
        }

        #endregion
    }
}

