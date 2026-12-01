using System.Globalization;

namespace OficinaSystem.Mobile.Converters;

// Cor do selo de status (mesma lógica de cores do sistema web)
public class StatusParaCorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value?.ToString() switch
    {
        "Aberta" => Color.FromArgb("#6B7280"),
        "AguardandoAprovacao" => Color.FromArgb("#D97706"),
        "Aprovada" => Color.FromArgb("#059669"),
        "Reprovada" => Color.FromArgb("#DC2626"),
        "EmExecucao" => Color.FromArgb("#2563EB"),
        "Concluida" => Color.FromArgb("#4F46E5"),
        "Cancelada" => Color.FromArgb("#4B5563"),
        _ => Colors.Gray
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}

public class InverterBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value is bool b && !b;
}

// true quando o texto não está vazio (para esconder rótulos sem conteúdo)
public class TemTextoConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => !string.IsNullOrWhiteSpace(value?.ToString());

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}
