using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Abdelrahman_Hamdy_Abdelhay.Models
{
    [Index (nameof(Name),IsUnique = true)]
    public class Team
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }

        public int CID  { get; set; }
        public Coach Coachh { get; set; }


        public IList<Player> Player { get; set; }
        public IList<Competion> Competion { get; set; }

    }
}
