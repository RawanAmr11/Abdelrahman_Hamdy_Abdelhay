using System.ComponentModel.DataAnnotations;

namespace Abdelrahman_Hamdy_Abdelhay.Models
{
    public class Competion
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Location { get; set; }
        public DateTime  Datee { get; set; }

        public IList<Team> Teams { get; set; }


    }
}
