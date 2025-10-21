using Abdelrahman_Hamdy_Abdelhay.DTOs;
using Abdelrahman_Hamdy_Abdelhay.Models;
using Abdelrahman_Hamdy_Abdelhay.Reposatiry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Abdelrahman_Hamdy_Abdelhay.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        private readonly ICoach coach;

        public CoachController(ICoach coach)
        {
            this.coach = coach;
        }
        [HttpGet]
        public async Task<IActionResult> get()
        {
            var a = await coach.firstcoachget();
            if (a == null)
            {
                return BadRequest(" not exist");
            }
            var x = a.Select(z => new getallcoaches
            {
                Id = z.Id,
                Name = z.Name,
                ExperianceYear = z.ExperianceYear,
                Specilization = z.Specilization,
                teams = a.Select(s => new Team
                {
                    Name = s.Team.Name,
                    City = s.Team.City,
                    Id = s.Team.Id,
                }),

            }).GroupBy(a => a.Specilization);
            return Ok(x);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> sec(int id)
        {
            var a = await coach.GetById(id);
            if (a == null)
            {
                return BadRequest("error");
            }
            var t = new getcoachbyid()
            {
                Name = a.Name,
                Id = a.Id,
                ExperianceYear = a.ExperianceYear,
                Specilization = a.Specilization,
                countplayer = a.Team.Player.Count(),

            };

            var  h = await coach.secondget(id);
            var  s = h.Select( d=> d.Team.Name);



            return Ok(s);
        }
    }
}


