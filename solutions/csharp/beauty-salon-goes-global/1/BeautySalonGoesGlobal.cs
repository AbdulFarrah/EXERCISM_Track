using System.Globalization;
public enum Location
{
    NewYork,
    London,
    Paris
}

public enum AlertLevel
{
    Early,
    Standard,
    Late
}

public static class Appointment
{
    public static DateTime ShowLocalTime(DateTime dtUtc) => dtUtc.ToLocalTime();

   public static DateTime Schedule(string appointmentDateDescription, Location location)
{
    bool isWindows = OperatingSystem.IsWindows();

    string zoneId = location switch
    {
        Location.NewYork => isWindows ? "Eastern Standard Time" : "America/New_York",
        Location.London  => isWindows ? "GMT Standard Time" : "Europe/London",
        Location.Paris   => isWindows ? "W. Europe Standard Time" : "Europe/Paris",
        _ => throw new ArgumentOutOfRangeException(nameof(location))
    };

    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
    DateTime localTime = DateTime.Parse(appointmentDateDescription, CultureInfo.InvariantCulture);

    return TimeZoneInfo.ConvertTimeToUtc(localTime, zone);
}

    public static DateTime GetAlertTime(DateTime appointment, AlertLevel alertLevel) =>
    alertLevel switch
    {
        AlertLevel.Early    => appointment.AddDays(-1),
        AlertLevel.Standard => appointment.AddMinutes(-105),
        AlertLevel.Late     => appointment.AddMinutes(-30),
        _ => throw new ArgumentOutOfRangeException(nameof(alertLevel))
    };

    public static bool HasDaylightSavingChanged(DateTime dt, Location location)
{
    bool isWindows = OperatingSystem.IsWindows();

    string zoneId = location switch
    {
        Location.NewYork => isWindows ? "Eastern Standard Time" : "America/New_York",
        Location.London  => isWindows ? "GMT Standard Time" : "Europe/London",
        Location.Paris   => isWindows ? "W. Europe Standard Time" : "Europe/Paris",
        _ => throw new ArgumentOutOfRangeException(nameof(location))
    };

    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);

    return zone.IsDaylightSavingTime(dt) != zone.IsDaylightSavingTime(dt.AddDays(-7));
}

    public static DateTime NormalizeDateTime(string dtStr, Location location)
{
    string cultureName = location switch
    {
        Location.NewYork => "en-US",
        Location.London  => "en-GB",
        Location.Paris   => "fr-FR",
        _ => throw new ArgumentOutOfRangeException(nameof(location))
    };

    return DateTime.TryParse(dtStr, new CultureInfo(cultureName), DateTimeStyles.None, out DateTime result)
        ? result
        : default;
}
}
