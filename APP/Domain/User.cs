using CORE.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Domain
{
    public class User : Record
    {
        [Required, StringLength(25)]
        public string UserName { get; set; }

        [Required, StringLength(15)]
        public string Password { get; set; }

        [StringLength(15)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        public Genders Gender { get; set; }

        public DateTime? BirthDate { get; set; }

        public DateTime RegistrationDate { get; set; }

        public double Score { get; set; }

        public bool IsOnline { get; set; }
        public int StatusId { get; set; }

        public Status Status { get; set; }

        public List<UserRole> UserRoles { get; set; }
            = new();

        [NotMapped]
        public List<int> RoleIds
        {
            get => UserRoles.Select(userRoleEntity
            => userRoleEntity.RoleId).ToList();
            set => UserRoles = value.Select(roleIdValue => new UserRole
            {
                RoleId = roleIdValue
            }).ToList();
        }

    }
}
