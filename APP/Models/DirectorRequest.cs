
using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace APP.Models
{
    public class DirectorRequest : Record
    {
        [Required]
        [StringLength(25)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(25)]
        public string LastName { get; set; }

        public bool IsRetired { get; set; }
    }
}
