using TradeVibe.API.Dtos;

namespace TradeVibe.API.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceDto> GetInvoiceByOrderCodeAsync(string orderCode);
        Task<byte[]> GeneratePdfInvoiceAsync(string orderCode);
    }
}
