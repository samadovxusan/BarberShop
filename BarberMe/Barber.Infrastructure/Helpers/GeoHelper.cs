namespace Barber.Infrastructure.Helpers;

public static class GeoHelper
{
    /// <summary>
    /// Hisoblaydi ikkita nuqta (latitude, longitude) orasidagi masofani kilometrda.
    /// Agar birorta qiymat null bo‘lsa, null qaytaradi.
    /// </summary>
    public static decimal? CalculateDistanceKm(decimal? lat1, decimal? lon1, decimal? lat2, decimal? lon2)
    {
        if (lat1 is null || lon1 is null || lat2 is null || lon2 is null)
            return null;

        const double EarthRadiusKm = 6371.0;

        // Radianlarga o'tkazish
        double dLat = DegreesToRadians((double)(lat2 - lat1));
        double dLon = DegreesToRadians((double)(lon2 - lon1));
        double lat1Rad = DegreesToRadians((double)lat1);
        double lat2Rad = DegreesToRadians((double)lat2);

        // Haversine formulasi
        double a = Math.Pow(Math.Sin(dLat / 2), 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Pow(Math.Sin(dLon / 2), 2);

        double c = 2 * Math.Asin(Math.Sqrt(a));
        double distance = EarthRadiusKm * c;

        return Math.Round((decimal)distance, 1);
    }

    private static double DegreesToRadians(double degrees) =>
        degrees * Math.PI / 180.0;
}