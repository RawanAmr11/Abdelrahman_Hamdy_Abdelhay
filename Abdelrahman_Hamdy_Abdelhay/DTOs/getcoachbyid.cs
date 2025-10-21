using System.ComponentModel.DataAnnotations;
using Abdelrahman_Hamdy_Abdelhay.Models;

namespace Abdelrahman_Hamdy_Abdelhay.DTOs
{
    public class getcoachbyid
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string Specilization { get; set; }
        [Required]
        public int ExperianceYear { get; set; }

        public int TeamName { get; set; }
        public int  countplayer { get; set; }

    }
}
