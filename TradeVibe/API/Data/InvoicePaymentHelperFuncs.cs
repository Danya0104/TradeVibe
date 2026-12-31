using Microsoft.EntityFrameworkCore;
using TradeVibe.API.Models;
using TradeVibe.API.Services.Interfaces;
using TradeVibe.Data;

namespace TradeVibe.API.Data
{
    public class InvoicePaymentHelperFuncs
    {
        private static string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";
        }

        public async static Task<Invoice?> GenerateInvoice(Order? item, AppDbContext context, INotificationService _notificationService)
        {
            if (item == null) return null;

            Invoice invoice = new Invoice()
            {
                IsActive = true,
                IsPaid = false,
                DateOfIssue = DateTime.Now,
                CreatedAt = DateTime.Now,
                Number = GenerateInvoiceNumber(),
                CustomerId = item.CustomerId,
            };


            await context.Invoices.AddAsync(invoice);
            await context.SaveChangesAsync();

            var discountForItem = (double)await GetOrderCouponsTotalDiscount(item.OrderCoupons) / item.OrderItems.Count;

            foreach (var orderItem in item.OrderItems)
            {
                InvoiceItem invoiceItem = new InvoiceItem()
                {
                    InvoiceId = invoice.Id,
                    BasePricePerUnit = orderItem.UnitPrice ?? decimal.Zero,
                    CreatedAt = DateTime.Now,
                    Discount = discountForItem,
                    IsActive = true,
                    ProductId = orderItem.ProductId ?? 0,
                    Quantity = orderItem.Quantity,
                    TaxRate = (double)AppConstants.TAXES_RATE,
                };

                await context.InvoiceItems.AddAsync(invoiceItem);
            }

            await context.SaveChangesAsync();

            var message = $"You can download your Invoice in the Order Detail page in your profile!";
            await _notificationService.AddNotificationForCustomerAsync(item.CustomerId, message);

            return await context.Invoices
               .Include(i => i.InvoiceItems)
                   .ThenInclude(it => it.Product)
               .FirstOrDefaultAsync(i => i.Id == invoice.Id);
        }

        private async static Task<bool> MarkInvoiceAsPaid(int invoiceId, Order order, AppDbContext context, INotificationService _notificationService)
        {
            var message = "";


            var invoice = await context.Invoices.FindAsync(invoiceId);
            if (invoice == null)
                return false;

            var payment = await GetPaymentByOrderId(order.Id, context);
            if (payment == null)
            {
                invoice.IsPaid = false;
                invoice.UpdatedAt = DateTime.Now;
                await context.SaveChangesAsync();

                message = $"You did not pay for your order #{invoice.Order.Code} yet!";
                await _notificationService.AddNotificationForCustomerAsync(invoice.CustomerId, message);

                return false;
            }

            invoice.PaymentId = payment.Id;
            invoice.IsPaid = true;
            invoice.UpdatedAt = DateTime.Now;

            await context.SaveChangesAsync();

            message = $"Your invoice #{invoice.Number} is paid!";
            await _notificationService.AddNotificationForCustomerAsync(invoice.CustomerId, message);

            return true;
        }

        public static async Task CreatePayment(Order order, string paymentMethodName,
            int invoiceId, AppDbContext context, INotificationService _notificationService)
        {
            var payment = new Payment
            {
                Amount = order.TotalAmount,
                OrderId = order.Id,
                IsActive = true,
                PaidAt = DateTime.Now,
                PaymentMethod = paymentMethodName,
                CreatedAt = DateTime.Now,
            };

            order.Payments.Add(payment);
            order.OrderStatus = "paid";
            order.UpdatedAt = DateTime.Now;

            context.Orders.Update(order);
            await context.SaveChangesAsync();

            var message = $"Your payment for the order #{order.Code} is succesfull!";
            await _notificationService.AddNotificationForCustomerAsync(order.CustomerId, message);

            await MarkInvoiceAsPaid(invoiceId, order, context, _notificationService);
        }

        public async static Task<Payment?> GetPaymentByOrderId(int orderId, AppDbContext context)
        {
            return await context.Payments
                .Include(p => p.PaymentMethod)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }

        public async static Task<decimal> GetOrderCouponsTotalDiscount(ICollection<OrderCoupon> orderCoupons)
        {
            decimal discountTotal = decimal.Zero;
            foreach (var coupon in orderCoupons)
            {
                discountTotal += coupon.DiscountApplied;
            }
            return discountTotal;
        }
    }
}
