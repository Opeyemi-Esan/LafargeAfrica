using LafargeAfrica.Dtos;
using LafargeAfrica.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LafargeAfrica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // Controller methods would go here

        
        [HttpGet("retrieve_users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var response = await _userService.GetAllUsers();
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] UserDto userDto)
        {
            var response = await _userService.Registration(userDto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var response = await _userService.Login(loginDto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("change_password")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> ChangePassword([FromBody] PasswordDto passwordDto)
        {
            var response = await _userService.ChangePassword(passwordDto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("update_user/{id}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> UpdateUser(int id, [FromForm] UpdateDto updateDto)
        {
            var response = await _userService.UpdateUser(id, updateDto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("update_profile_picture")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> UpdateProfilePicture([FromForm] ProfilePictureDto profilePictureDto)
        {
            var response = await _userService.UpdateProfilePicture(profilePictureDto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("delete_user/{email}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> DeleteUser(string email)
        {
            var response = await _userService.DeleteUser(email);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("get_user/{id}")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var response = await _userService.GetUserById(id);
            return StatusCode((int)response.StatusCode, response);
        }

    }
}
