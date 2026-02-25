using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.BLL.Interface;
using server.Models;
using server.Models.DTO;
using System.Data;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly ILogger<UserController> logger;
        private readonly ITokenService tokenService;

        public UserController(IUserService userService, ILogger<UserController> logger,ITokenService tokenService )
        {
            this.userService = userService;
            this.logger = logger;
            this.tokenService = tokenService;
        }
        // GET: api/<UserController>
        [Authorize(Roles = "Manager")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> Get()
        {
            logger.LogInformation("Fetching all users");
            var  users= await userService.GetUsers();
            return Ok(users);
        }

        // GET api/<UserController>/5
        
        [HttpGet("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<UserDTO>> Get(int id)
        {
            logger.LogInformation($"Fetching user with id: {id}");
            var userDto = await userService.GetById(id);
            return Ok(userDto);
        }

        // POST api/<UserController>
        [HttpPost("register")]
            
        public async Task<ActionResult> Register([FromBody] UserDTO userDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            logger.LogInformation($"Registering new user: {userDTO.Email}");
            logger.LogDebug($"Add user debug:{userDTO.FirstName} - {userDTO.LastName} ");

            await userService.Register(userDTO);
            return Ok(new { message = "User created successfully" });
        }

        // Login api/<UserController>
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] LoginDTO loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // 1. קריאה ל-Service לקבלת הטוקן
            var user = await userService.Login(loginDto.Email, loginDto.Password);

            // 2. אם חזר null - הפרטים לא נכונים
            if (user == null)
            {
                logger.LogWarning($"Login failed for email: {loginDto.Email}");
                return Unauthorized("מייל או סיסמה שגויים");
            }

            var tokenString = tokenService.GenerateToken(user);
             
            // 3. החזרת הטוקן לקליינט בתוך אובייקט JSON
            return Ok(new
            {
                Token = tokenString,
                UserName = user.FirstName,         
            });
        }


        
    }
}