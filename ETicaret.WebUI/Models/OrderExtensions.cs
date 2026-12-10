using ETicaret.Entity.Enums;

namespace ETicaret.WebUI.Models;

public static class OrderExtensions
{
    public static string ToText(this OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Beklemede",
        OrderStatus.Preparing => "Hazırlanıyor",
        OrderStatus.Shipped => "Kargoya verildi",
        OrderStatus.Delivered => "Teslim edildi",
        OrderStatus.Cancelled => "İptal edildi",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this OrderStatus status) => status switch
    {
        OrderStatus.Pending => "badge-warning",
        OrderStatus.Preparing => "badge-info",
        OrderStatus.Shipped => "badge-primary",
        OrderStatus.Delivered => "badge-success",
        OrderStatus.Cancelled => "badge-danger",
        _ => "badge-secondary"
    };

    // Veritabanında tarihler UTC saklanıyor, ekranda Türkiye saati göster
    private static readonly TimeZoneInfo TurkeyZone = FindTurkeyZone();

    private static TimeZoneInfo FindTurkeyZone()
    {
        foreach (var id in new[] { "Europe/Istanbul", "Turkey Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch { /* sıradakini dene */ }
        }
        return TimeZoneInfo.Local;
    }

    public static DateTime ToTurkeyTime(this DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TurkeyZone);
}