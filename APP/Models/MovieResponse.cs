
using CORE.Domain;
using System;
using System.ComponentModel;
using System.Collections.Generic;

namespace APP.Models
{
    public class MovieResponse : Record
    {
        [DisplayName("Movie Name")]
        public string Name { get; set; }

        [DisplayName("Release Date")]
        public DateTime? ReleaseDate { get; set; }

        [DisplayName("Total Revenue")]
        public decimal TotalRevenue { get; set; }

        [DisplayName("Director")]
        public int DirectorId { get; set; }

        [DisplayName("Director Name")]
        public string DirectorNameR { get; set; }

        public DirectorResponse DirectorR { get; set; }

        [DisplayName("Genre Count")]
        public int GenreCountR { get; set; }

        [DisplayName("Genre Names")]
        public string GenreNamesR { get; set; }

        [DisplayName("Genres")]
        public List<GenreResponse> GenresR { get; set; }
            = new List<GenreResponse>();


    }
}
