using Microsoft.AspNetCore.Mvc;
using Todo_Application.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Todo_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIController : ControllerBase
    {
        private readonly APILogic _APILogic;

        public APIController(APILogic apiuserLogic)
        {
            _APILogic = apiuserLogic;
        }

        [HttpGet("ListOfUsers")]
        public IEnumerable<APIModel> List()
        {
            return _APILogic.ListOfUsers();
        }


        [HttpGet("{id}/SearchUserID")]
        public APIModel GetById(int id)
        {
            return _APILogic.ListOfUsers().Find(x => x.UserID == id);
        }

        [HttpPost("AddUsers")]
        public IActionResult Insert([FromBody] APIModel obj)
        {
            _APILogic.InsertUser(obj);
            return Ok();
        }

        [HttpPut("{id}/UpdateUsers")]
        public IActionResult Update(int id, [FromBody] APIModel obj)
        {
            obj.UserID = id;
            _APILogic.UpdateUser(obj);
            return Ok();
        }

        [HttpDelete("{id}/DeleteUsers")]
        public IActionResult Delete(int id)
        {
            _APILogic.DeleteUser(id);
            return Ok();
        }
    }
}
