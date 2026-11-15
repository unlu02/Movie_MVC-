using CORE.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Domain
{
    public class Status : Record
    {
        [Required, StringLength(25)]
        public string Title { get; set; } = null!;
        public List<User> Users { get; set; } = new();
    }
}
