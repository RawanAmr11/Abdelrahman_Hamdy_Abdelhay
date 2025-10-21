using Abdelrahman_Hamdy_Abdelhay.Models;
using System.ComponentModel.DataAnnotations;

namespace Abdelrahman_Hamdy_Abdelhay.DTOs
{
    public class getallcoaches
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string Specilization { get; set; }
        [Required]
        public int ExperianceYear { get; set; }
        public IEnumerable<Team> teams { get; set; }

    }
    public class teamsz
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }


    }



}
