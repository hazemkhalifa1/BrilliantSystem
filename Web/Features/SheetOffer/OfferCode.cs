namespace BrilliantSystem.Web.Models;

/// <summary>
/// Mirrors Application.Features.SheetOffers.SheetOfferCode so the editor can
/// preview the code the API will generate: BE-QI-{YY}-{ProjectNum}-Rev{NN}.
/// </summary>
public static class OfferCode
{
    public const string Prefix = "BE-QI";

    public static string Build(int year, int? projectNum, int revision)
    {
        var yy = ((year % 100) + 100) % 100;
        var number = projectNum is > 0 ? projectNum.Value.ToString() : "000";
        return $"{Prefix}-{yy:00}-{number}-Rev{revision:00}";
    }

    /// <summary>Code of a new offer (Rev00); the project part is a placeholder until one is picked.</summary>
    public static string Preview(int year, int? projectNum)
        => projectNum is > 0 ? Build(year, projectNum, 0) : $"{Prefix}-{((year % 100) + 100) % 100:00}-…-Rev00";
}
