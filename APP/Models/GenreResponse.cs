using CORE.Domain;
using System.Collections.Generic;
using System.ComponentModel;

namespace APP.Models
{
    public class GenreResponse : Record
    {
        [DisplayName("Genre Name")]
        public string Name { get; set; }

        [DisplayName("Movie Count")]
        public int MovieCountR { get; set; }

        [DisplayName("Movie Names")]
        public string MovieNamesR { get; set; }

        [DisplayName("Movies")]
        public List<MovieResponse> MoviesR { get; set; }
            = new List<MovieResponse>();
    }
}