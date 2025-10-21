using Abdelrahman_Hamdy_Abdelhay.DTOs;
using Abdelrahman_Hamdy_Abdelhay.Models;
using Abdelrahman_Hamdy_Abdelhay.Reposatiry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Abdelrahman_Hamdy_Abdelhay.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayer player;

        public PlayerController(IPlayer player)
        {
            this.player = player;
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> update(int id , [FromBody] Updateplayer updateplayer)
        {
            var a = await player.GetById(id);
            var t = new Updateplayer
            {    
                Position= updateplayer.Position,
            };
            await player.Update(a); 
            return Ok("Done");
        }
        [HttpGet]
        public async Task<IActionResult> topyoung()
        {
           var a = await player.GetAll();
            var t = a.Select(p => new youngteamdto
            {
                Name = p.Team.Name,
                City = p.Team.City,
                Id = p.Team.Id,
                //Players = a.Select(p => new youngguy
                //{
                //    Age=p.Age,
                //}).Min(a => a.Age)
            });
            return Ok(t);

        }





    }
}
