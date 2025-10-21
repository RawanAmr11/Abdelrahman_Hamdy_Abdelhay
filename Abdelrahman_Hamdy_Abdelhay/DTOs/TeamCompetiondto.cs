using System.ComponentModel.DataAnnotations;
using Abdelrahman_Hamdy_Abdelhay.Models;

namespace Abdelrahman_Hamdy_Abdelhay.DTOs
{
    public class TeamCompetiondto
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }
        public int  nomofplayers { get; set; }

        public IList<Competion> competionn { get; set; }

    }
}
