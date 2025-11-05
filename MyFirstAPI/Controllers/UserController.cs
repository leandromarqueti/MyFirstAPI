using Microsoft.AspNetCore.Mvc;
using MyFirstAPI.Communication.Requests;
using MyFirstAPI.Communication.Response;

namespace MyFirstAPI.Controllers;

public class UserController : MyFirstApiBaseController
{
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]

    /*public IActionResult Get([FromHeader] int id, [FromHeader] string? nickname)
    {                      //[FromQuery] [FromHeader] [FromRoute] //? Permite nulo          
        var response = new User
        {
            Id = 1,
            Age = 31,
            Name = "Leandro"
        };

        return Ok(response);
    }
    */

    public IActionResult GetById([FromRoute] int id) {
        var response = new User
        {
            Id = 1,
            Age = 31,
            Name = "Leandro"
        };

        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterUserJson), StatusCodes.Status201Created)]
    public IActionResult Create([FromBody] RequestRegisterUserJson request)
    {
        var response = new ResponseRegisterUserJson
        {
            Id = 1,
            Name = request.Name,
        };

        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")] //pela rota ou token
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Update([FromRoute] int id, [FromBody] RequestUpdateUserProfileJson request)
    {                           //pela rota ou token
        return NoContent();
    }

    [HttpDelete]
    //[Route("{id}")] //pela rota ou token
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Delete()
    {
        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<User>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var response = new List<User>()
        {
            new User() { Id = 1, Age = 7, Name = "Leandro" },
            new User() { Id = 2, Age = 7, Name = "Marqueti" }
        };
        var key = GetCustomKey();

        return Ok(response);
    } 
    
    [HttpPut("change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult ChangePassword([FromBody] RequestChangePasswordJson request)
    {
        return NoContent();
    }
    
}
