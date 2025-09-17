using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Barber.Infrastructure.Helpers;

public static class HttpContextHelper
{
    public static IHttpContextAccessor Accessor { get; set; }
    public static HttpContext? HttpContext => Accessor?.HttpContext;
    public static IHeaderDictionary? ResponseHeaders => HttpContext?.Response?.Headers;
    public static Guid? UserId => GetUserId();
    public static string? UserRole => HttpContext?.User.FindFirst("Role")?.Value;


    public static IHeaderDictionary RequestHeaders => HttpContext?.Request?.Headers; // qo‘shildi
    public static string Lang => GetLang();

    private static Guid? GetUserId()
    {
        string value = HttpContext?.User?.Claims.FirstOrDefault(p => p.Type == ClaimTypes.NameIdentifier)?.Value;

        bool canParse = Guid.TryParse(value, out Guid id);
        return canParse ? id : null;
    }

    private static string GetLang()
    {
        if (RequestHeaders != null && RequestHeaders.TryGetValue("Lang", out var langValue))
        {
            return langValue.ToString().ToLower();
        }

        return "uz"; // default til
    }
}