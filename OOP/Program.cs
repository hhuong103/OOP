using System;
using System.Collections.Generic;
using System.Globalization;

public abstract class Invoice
{
    public string InvoiceCode { get; set; }
    public DateTime Date { get; set; }
    public string CustomerName { get; set; }
    public string RoomCode { get; set; }
    public decimal UnitPrice { get; set; }

    public Invoice(string invoiceCode, DateTime date, string customerName, string roomCode, decimal unitPrice)
    {
        InvoiceCode = invoiceCode;
        Date = date;
        CustomerName = customerName;
        RoomCode = roomCode;
        UnitPrice = unitPrice;
    }

    public abstract decimal CalculateTotal();
}

public class HourlyInvoice : Invoice
{
    public int RentalHours { get; set; }

    public HourlyInvoice(string invoiceCode, DateTime date, string customerName, string roomCode, decimal unitPrice, int rentalHours)
        : base(invoiceCode, date, customerName, roomCode, unitPrice)
    {
        RentalHours = rentalHours;
    }

    public override decimal CalculateTotal()
    {
        if (RentalHours > 30)
        {
            throw new InvalidOperationException("Hourly invoice should not be used for more than 30 hours.");
        }

        int billableHours = RentalHours > 24 ? 24 : RentalHours;
        return billableHours * UnitPrice;
    }
}

public class DailyInvoice : Invoice
{
    public int RentalDays { get; set; }

    public DailyInvoice(string invoiceCode, DateTime date, string customerName, string roomCode, decimal unitPrice, int rentalDays)
        : base(invoiceCode, date, customerName, roomCode, unitPrice)
    {
        RentalDays = rentalDays;
    }

    public override decimal CalculateTotal()
    {
        decimal total = RentalDays * UnitPrice;
        if (RentalDays > 7)
        {
            int discountDays = RentalDays - 7;
            decimal discountPrice = UnitPrice * 0.8m; // 20% discount
            total -= discountDays * (UnitPrice - discountPrice);
        }
        return total;
    }
}

public class InvoiceManager
{
    private List<Invoice> invoices = new List<Invoice>();

    public void ImportInvoices(List<Invoice> importedInvoices)
    {
        invoices.AddRange(importedInvoices);
    }

    public List<Invoice> ExportInvoices()
    {
        return invoices;
    }

    public decimal CalculateTotalForType<T>() where T : Invoice
    {
        decimal total = 0;
        foreach (var invoice in invoices)
        {
            if (invoice is T typedInvoice)
            {
                total += typedInvoice.CalculateTotal();
            }
        }
        return total;
    }

    public decimal CalculateAverageAmountForSeptember2023()
    {
        var septemberInvoices = invoices.FindAll(invoice => invoice.Date.Month == 9 && invoice.Date.Year == 2023);
        decimal totalAmount = 0;
        foreach (var invoice in septemberInvoices)
        {
            totalAmount += invoice.CalculateTotal();
        }
        return septemberInvoices.Count > 0 ? totalAmount / septemberInvoices.Count : 0;
    }
}
