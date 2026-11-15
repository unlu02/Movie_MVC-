
using CORE.Domain;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APP.Models
{
    public class MovieRequest : Record
    {
        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalRevenue { get; set; }

        [Required]
        public int DirectorId { get; set; }

        [DisplayName("Genres")]
        public List<int> GenreIds { get; set; }
    }
}
