using Abdelrahman_Hamdy_Abdelhay.DTOs;
using Abdelrahman_Hamdy_Abdelhay.Models;
using Abdelrahman_Hamdy_Abdelhay.Reposatiry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Abdelrahman_Hamdy_Abdelhay.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeam team;
        private readonly ICoach coach;


        public TeamController(ITeam team, ICoach coach)
        {
            this.team = team;
            this.coach = coach;
        }

        [HttpPost]
        public async Task<IActionResult> add([FromBody] CreateTeamdto createTeamdto)
        {

              var s = new Team
            {
                Name=  createTeamdto.Name,
                City= createTeamdto.City,
                CID= createTeamdto.CID,
               
            };

            await team.Creat(s);
          return Ok("Added Succsefully");
        }

        [HttpGet]
        public async Task<IActionResult> noncompeion()
        {
            var a = await team.getteam();
            var x = a.Select( a=> new TeamCompetiondto
            {
               Name = a.Name,
               City = a.City,
               Id = a.Id,
               competionn = a.Competion,
               nomofplayers= a.Player.Count(),

            }).OrderDescending();
            if (a.Any())
            {
                return BadRequest("there is a competion");
            }

            return Ok(x);

        }









    }

}
