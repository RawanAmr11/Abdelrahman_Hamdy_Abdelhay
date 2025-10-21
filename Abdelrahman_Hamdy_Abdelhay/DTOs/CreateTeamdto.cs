using System.ComponentModel.DataAnnotations;

namespace Abdelrahman_Hamdy_Abdelhay.DTOs
{
    public class CreateTeamdto
    {
 
        [Required]
        public string Name { get; set; }
        public string City { get; set; }

        public int CID { get; set; }
    }
}
