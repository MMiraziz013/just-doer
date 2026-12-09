namespace ApplicationLayer.Common.Extensions;

public static class DateTimeExtensions
{
    /// <summary>
    /// Postgres "timestamp with time zone" only accepts UTC values.
    /// Treats unspecified values as UTC and converts local values to UTC.
    /// </summary>
    public static DateTime ToUtc(this DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    public static DateTime? ToUtc(this DateTime? value) => value?.ToUtc();
}
