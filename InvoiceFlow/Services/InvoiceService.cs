using InvoiceFlow.DataAccess.Repositories;
using InvoiceFlow.Models;
using InvoiceFlow.Models.DTOs;
using InvoiceFlow.Models.Entities;

namespace InvoiceFlow.Services;

public class InvoiceService : IInvoiceService
{
    private readonly InvoiceRepository _invoiceRepository;
    private readonly ILogger<InvoiceService> _logger;

    public InvoiceService(
        InvoiceRepository invoiceRepository,
        ILogger<InvoiceService> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceRequest request, int userId)
    {
        _logger.LogInformation("📄 CREATING INVOICE - User: {UserId}, Amount: {Amount}, Vendor: {Vendor}", userId, request.Amount, request.VendorName);

        if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
            throw new ArgumentException("Invoice number is required.");

        if (request.Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(request.VendorName))
            throw new ArgumentException("Vendor name is required.");

        var invoice = new Invoice
        {
            InvoiceNumber = request.InvoiceNumber,
            Amount = request.Amount,
            VendorName = request.VendorName,
            IsPreferredVendor = request.IsPreferredVendor,
            Description = request.Description,
            UserId = userId,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        var createdInvoice = await _invoiceRepository.CreateAsync(invoice);
        _logger.LogInformation("✅ INVOICE CREATED - ID: {InvoiceId}, Number: {InvoiceNumber}", createdInvoice.Id, createdInvoice.InvoiceNumber);
        return MapToDto(createdInvoice);
    }

    public async Task<InvoiceDto?> GetInvoiceAsync(int invoiceId)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
        return invoice == null ? null : MapToDto(invoice);
    }

    public async Task<List<InvoiceDto>> GetUserInvoicesAsync(int userId)
    {
        var invoices = await _invoiceRepository.GetByUserIdAsync(userId);
        return invoices.Select(MapToDto).ToList();
    }

    public async Task<List<InvoiceDto>> GetAllInvoicesAsync()
    {
        var invoices = await _invoiceRepository.GetAllAsync();
        return invoices.Select(MapToDto).ToList();
    }

    public async Task<InvoiceDto?> UpdateInvoiceAsync(int invoiceId, UpdateInvoiceRequest request)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);

        if (invoice == null)
            throw new InvalidOperationException($"Invoice {invoiceId} not found.");

        if (invoice.Status != "Pending")
            throw new InvalidOperationException("Only pending invoices can be updated.");

        invoice.InvoiceNumber = request.InvoiceNumber;
        invoice.Amount = request.Amount;
        invoice.VendorName = request.VendorName;
        invoice.IsPreferredVendor = request.IsPreferredVendor;
        invoice.Description = request.Description;
        invoice.UpdatedAt = DateTime.UtcNow;

        var updatedInvoice = await _invoiceRepository.UpdateAsync(invoice);
        return MapToDto(updatedInvoice);
    }

    public async Task DeleteInvoiceAsync(int invoiceId)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);

        if (invoice == null)
            throw new InvalidOperationException($"Invoice {invoiceId} not found.");

        if (invoice.Status != "Pending")
            throw new InvalidOperationException("Only pending invoices can be deleted.");

        await _invoiceRepository.DeleteAsync(invoiceId);
    }

    private static InvoiceDto MapToDto(Invoice invoice)
    {
        return new InvoiceDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            Amount = invoice.Amount,
            VendorName = invoice.VendorName,
            IsPreferredVendor = invoice.IsPreferredVendor,
            Status = invoice.Status,
            Description = invoice.Description,
            UserId = invoice.UserId,
            CreatedAt = invoice.CreatedAt,
            UpdatedAt = invoice.UpdatedAt
        };
    }
}
