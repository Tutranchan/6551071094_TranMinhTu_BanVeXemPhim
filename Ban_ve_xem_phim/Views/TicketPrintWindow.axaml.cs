using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Ban_ve_xem_phim.Models;

namespace Ban_ve_xem_phim.Views;

public partial class TicketPrintWindow : Window
{
    private readonly Ticket _ticket;

    public TicketPrintWindow() : this(new Ticket { Code = "V00001", Movie = "Demo", Show = "19:30 - Phòng 01", Seats = "A1", TotalAmount = 90_000 }) { }

    public TicketPrintWindow(Ticket ticket)
    {
        InitializeComponent();
        _ticket = ticket;

        TCode.Text = ticket.Code;
        TMovie.Text = ticket.Movie;
        TShow.Text = $"{ticket.Show}  •  {ticket.ShowDate:dd/MM/yyyy}";
        TSeats.Text = string.IsNullOrWhiteSpace(ticket.SeatDetail) ? ticket.Seats : ticket.SeatDetail;
        TCount.Text = $"{Math.Max(1, ticket.SeatCount)} người";

        long ticketAmt = ticket.TicketAmount > 0 ? ticket.TicketAmount : ticket.TotalAmount;
        TTicketAmt.Text = Navigator.Money(ticketAmt);

        if (ticket.HolidaySurcharge > 0)
        {
            HolidayRow.IsVisible = true;
            THolidayLbl.Text = $"  (đã gồm phụ thu {ticket.HolidayName})";
            THolidayAmt.Text = Navigator.Money(ticket.HolidaySurcharge);
        }
        if (ticket.FoodAmount > 0)
        {
            FoodRow.IsVisible = true;
            TFoodAmt.Text = Navigator.Money(ticket.FoodAmount);
        }
        if (ticket.DiscountAmount > 0)
        {
            DiscRow.IsVisible = true;
            TDiscAmt.Text = "-" + Navigator.Money(ticket.DiscountAmount);
        }
        TTotal.Text = Navigator.Money(ticket.TotalAmount);

        TCustomer.Text = $"Khách: {ticket.Customer}";
        TPay.Text = $"Kênh: {ticket.Channel} ({ticket.PaymentMethod}) • {ticket.Status}";
        TTime.Text = $"Xuất vé: {ticket.CreatedAt:dd/MM/yyyy HH:mm}";

        BuildQrPattern(ticket.Code);

        BtnPrint.Click += (_, _) => ExportAndOpen();
        BtnClose.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.Key == Key.Escape) Close(); };
    }

    private void BuildQrPattern(string seed)
    {
        var dark = new SolidColorBrush(Color.Parse("#0F172A"));
        var light = Brushes.Transparent;
        int hash = seed.GetHashCode();
        for (int r = 0; r < 7; r++)
        {
            for (int c = 0; c < 7; c++)
            {
                bool corner = (r < 2 && c < 2) || (r < 2 && c > 4) || (r > 4 && c < 2);
                bool bit = corner || ((hash >> ((r * 7 + c) % 30)) & 1) == 1;
                QrGrid.Children.Add(new Border { Background = bit ? dark : light });
            }
        }
    }

    private void ExportAndOpen()
    {
        try
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "printed_tickets");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, $"{_ticket.Code}.html");
            File.WriteAllText(path, BuildHtml(), Encoding.UTF8);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            SaveNote.Text = $"Đã tạo bản in tại: {path}";
            SaveNote.IsVisible = true;
        }
        catch (Exception ex)
        {
            SaveNote.Text = $"Không mở được trình duyệt in: {ex.Message}";
            SaveNote.IsVisible = true;
        }
    }

    private string BuildHtml()
    {
        string E(string s) => WebUtility.HtmlEncode(s);
        var holidayHtml = _ticket.HolidaySurcharge > 0
            ? $"<tr><td>Phụ thu {_ticket.HolidayName} (trong tiền vé)</td><td class='r'>{Navigator.Money(_ticket.HolidaySurcharge)}</td></tr>"
            : "";
        var foodHtml = _ticket.FoodAmount > 0
            ? $"<tr><td>Bắp nước &amp; Combo</td><td class='r'>{Navigator.Money(_ticket.FoodAmount)}</td></tr>"
            : "";
        var discHtml = _ticket.DiscountAmount > 0
            ? $"<tr><td>Giảm giá</td><td class='r'>-{Navigator.Money(_ticket.DiscountAmount)}</td></tr>"
            : "";

        return $@"<!DOCTYPE html>
<html lang='vi'><head><meta charset='utf-8'><title>Vé {E(_ticket.Code)}</title>
<style>
  body {{ font-family: Segoe UI, Arial, sans-serif; background:#f1f5f9; padding:24px; }}
  .ticket {{ width:360px; margin:0 auto; background:#fff; border:1px dashed #64748b; border-radius:12px; padding:20px; }}
  h2 {{ margin:0; font-size:18px; }} .sub {{ color:#64748b; font-size:12px; margin-bottom:12px; }}
  .code {{ float:right; background:#0f172a; color:#38bdf8; padding:4px 10px; border-radius:6px; font-weight:700; }}
  .movie {{ font-size:18px; font-weight:700; margin:10px 0 4px; }}
  .seat {{ background:#e2e8f0; padding:10px; border-radius:8px; margin:10px 0; font-weight:700; }}
  table {{ width:100%; border-collapse:collapse; font-size:13px; }} td {{ padding:4px 0; }} .r {{ text-align:right; }}
  .total td {{ border-top:1px solid #cbd5e1; padding-top:8px; font-size:16px; font-weight:700; }}
  .foot {{ text-align:center; color:#64748b; font-size:11px; margin-top:12px; }}
  @media print {{ body {{ background:#fff; padding:0; }} .no-print {{ display:none; }} }}
</style></head><body>
<div class='ticket'>
  <span class='code'>{E(_ticket.Code)}</span>
  <h2>CINETIX CINEMA</h2><div class='sub'>VÉ XEM PHIM / MOVIE TICKET</div>
  <div class='movie'>{E(_ticket.Movie)}</div>
  <div>{E(_ticket.Show)} • {_ticket.ShowDate:dd/MM/yyyy}</div>
  <div class='seat'>Ghế: {E(string.IsNullOrWhiteSpace(_ticket.SeatDetail) ? _ticket.Seats : _ticket.SeatDetail)}</div>
  <table>
    <tr><td>Tiền vé ({Math.Max(1, _ticket.SeatCount)} người)</td><td class='r'>{Navigator.Money(_ticket.TicketAmount > 0 ? _ticket.TicketAmount : _ticket.TotalAmount)}</td></tr>
    {holidayHtml}{foodHtml}{discHtml}
    <tr class='total'><td>TỔNG CỘNG</td><td class='r'>{Navigator.Money(_ticket.TotalAmount)}</td></tr>
  </table>
  <div class='foot'>Khách: {E(_ticket.Customer)} • {E(_ticket.Channel)} ({E(_ticket.PaymentMethod)})<br/>Xuất vé: {_ticket.CreatedAt:dd/MM/yyyy HH:mm}</div>
</div>
<p class='no-print' style='text-align:center'><button onclick='window.print()'>In vé ngay</button></p>
</body></html>";
    }

    public static void ShowFor(Control caller, Ticket ticket)
    {
        var w = new TicketPrintWindow(ticket);
        if (TopLevel.GetTopLevel(caller) is Window owner) _ = w.ShowDialog(owner);
        else w.Show();
    }
}
