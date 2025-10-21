using Abdelrahman_Hamdy_Abdelhay.DTOs;
using Abdelrahman_Hamdy_Abdelhay.Reposatiry;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Abdelrahman_Hamdy_Abdelhay.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompetionController : ControllerBase
    {
        private readonly ICompetion competion;
        public CompetionController(ICompetion competion)
        {
            this.competion = competion;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> hy(int id)
        {
            var a = await competion.GetById(id);
            if (a == null)
            {
                return BadRequest("not found");
            }
            await competion.Delete(a);
            return Ok("Deleted Succefully");
        }
        [HttpGet]
        public async Task<IActionResult> lastget()
        {
            var a = await competion.lastget();
            var t = a.Select(o => new lastdto
            {
                Title = o.Title,
                Id = o.Id,
                Location = o.Location,
            });

            return Ok(t);   

        }





    }
}
