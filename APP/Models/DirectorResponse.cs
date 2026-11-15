
using CORE.Domain;
using System.Collections.Generic;
using System.ComponentModel;

namespace APP.Models
{
    public class DirectorResponse : Record
    {
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Last Name")]
        public string LastName { get; set; }

        [DisplayName("Retired")]
        public bool IsRetired { get; set; }

        // FirstName + LastName
        [DisplayName("Full Name")]
        public string FullNameR { get; set; }

        // Related Movies as DTOs
        [DisplayName("Movies")]
        public List<MovieResponse> MoviesR { get; set; }
            = new List<MovieResponse>();

        //[DisplayName("Movies")]
        // public List<MovieResponse> MoviesR { get; set; }
        [DisplayName("Retired")]
        public string IsRetiredR { get; set; }

        [DisplayName("Movie Count")]
        public int MovieCountR { get; set; }

        [DisplayName("Movie Names")]
        public string MovieNamesR { get; set; }
    }
}
