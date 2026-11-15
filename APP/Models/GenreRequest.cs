
using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace APP.Models
{
    public class GenreRequest : Record
    {
        [Required]
        [StringLength(25)]
        public string Name { get; set; }
    }
}
