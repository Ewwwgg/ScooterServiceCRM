using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
namespace ScooterServiceCRM.Models;
public static class Labels
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");
    public static string Label(this Enum value) =>
        value.GetType().GetField(value.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();
    public static string Money(this decimal value) => value.ToString("N2", Ukrainian) + " грн";
    public static string Title(this IRecord row) => row switch
    {
        Client c => c.Name,
        Scooter s => s.Model,
        ServiceRequest r => r.Description,
        _ => ""
    };
}
