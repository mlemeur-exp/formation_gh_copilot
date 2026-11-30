namespace DevisObseques.Api.Tests;

/// <summary>Horloge figée à une date donnée, pour des tests déterministes.</summary>
internal sealed class HorlogeFixe(DateOnly aujourdhui) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(aujourdhui.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
