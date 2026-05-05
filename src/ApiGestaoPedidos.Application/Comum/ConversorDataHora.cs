namespace ApiGestaoPedidos.Application.Comum;

public static class ConversorDataHora
{
    private const string TimeZoneIdWindows = "E. South America Standard Time";
    private const string TimeZoneIdLinux = "America/Sao_Paulo";

    public static DateTime ConverterUtcParaSaoPaulo(DateTime dataUtc)
    {
        var timezone = ObterTimeZoneSaoPaulo();

        var dataComKindUtc = DateTime.SpecifyKind(dataUtc, DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(dataComKindUtc, timezone);
    }

    public static DateTime? ConverterUtcParaSaoPaulo(DateTime? dataUtc)
    {
        if (dataUtc is null)
            return null;

        return ConverterUtcParaSaoPaulo(dataUtc.Value);
    }

    private static TimeZoneInfo ObterTimeZoneSaoPaulo()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneIdWindows);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneIdLinux);
        }
    }
}