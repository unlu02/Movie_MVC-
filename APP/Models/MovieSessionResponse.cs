using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Models
{
    /// <summary>
    /// A movie kept in the session (watchlist) of an authenticated user.
    /// The values are copied from MovieResponse when the movie is added
    /// so the watchlist can be displayed without querying the database.
    /// </summary>
    public class MovieSessionResponse
    {
        // The user who owns this watchlist item.
        public int AuthenticatedUserId { get; set; }

        public int MovieId { get; set; }

        [DisplayName("Movie Name")]
        public string Name { get; set; }

        [DisplayName("Release Date")]
        public string ReleaseDateText { get; set; }

        public decimal TotalRevenue { get; set; }

        [DisplayName("Total Revenue")]
        public string TotalRevenueText { get; set; }

        [DisplayName("Director")]
        public string DirectorName { get; set; }

        [DisplayName("Genres")]
        public string GenreNames { get; set; }
    }
}
