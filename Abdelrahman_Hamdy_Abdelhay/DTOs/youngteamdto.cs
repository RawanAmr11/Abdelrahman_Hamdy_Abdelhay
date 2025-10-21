using Abdelrahman_Hamdy_Abdelhay.Models;
using System.ComponentModel.DataAnnotations;

namespace Abdelrahman_Hamdy_Abdelhay.DTOs
{
    public class youngteamdto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string City { get; set; }

        public int CID { get; set; }
        public Coach Coachh { get; set; }


        public IList<Player> Players { get; set; }


    }



    public class youngguy
    {
        public int Age { get; set; }
    }
}
