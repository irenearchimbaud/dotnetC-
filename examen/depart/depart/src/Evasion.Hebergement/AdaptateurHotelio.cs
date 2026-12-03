using System.Globalization;
using Evasion.Hebergement.Externe;

namespace Evasion.Hebergement;

public class AdaptateurHotelio : IFournisseurHebergement
{
    private readonly HotelioClient _hotelio;

    public AdaptateurHotelio(HotelioClient hotelio) => _hotelio = hotelio;

    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {

        string checkIn = arrivee.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        try
        {
            HotelioHotel[] hotels = _hotelio.Search(ville, checkIn, nuits);

//cts pour 1 nuit
            return hotels
                .Select(h => new Offre(h.Name, h.NightlyRateCents * nuits / 100m))
                .ToList();
        }
        catch (HotelioUnavailableException)
        {
 // panne : aucune offre, le comparateur continue avec les autres fournisseurs
            return [];
        }
    }
}