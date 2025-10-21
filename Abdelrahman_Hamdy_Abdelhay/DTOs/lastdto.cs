using System.ComponentModel.DataAnnotations;
using Abdelrahman_Hamdy_Abdelhay.Models;

namespace Abdelrahman_Hamdy_Abdelhay.DTOs
{
    public class lastdto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Location { get; set; }
        public IList<Team>  teamss { get; set; }
    }
    public class teamzz
    {
       
        public string nomberopartecipatingteam { get; set; }
        public IList<Player> playerss { get; set; }
    }
    public class playrz
    {
        public string totalnomberofPLayers { get; set; }
    }

}
