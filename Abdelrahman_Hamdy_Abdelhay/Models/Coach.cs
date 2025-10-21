using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Abdelrahman_Hamdy_Abdelhay.Models
{
    public class Coach
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string Specilization { get; set; }
        [Required]
        public int ExperianceYear { get; set; }
       
        public Team Team { get; set; }

    }
}
