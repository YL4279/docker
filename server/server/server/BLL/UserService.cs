using AutoMapper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using server.BLL.Interface;
using server.DAL;
using server.DAL.Interface;
using server.Models;
using server.Models.DTO;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using server.Exceptions;

namespace server.BLL
{
    public class UserService:IUserService
    {

        // Dependency Injection
        private readonly IUserDAL _userDAL;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;

        // Constructor
        public UserService(IUserDAL userDAL,IMapper mapper, IConfiguration configuration)
        {
            this._userDAL = userDAL;
            this.mapper = mapper;
            this.configuration = configuration;
        }

        // Methods
        public async Task<List<UserDTO>> GetUsers()
        {
            var users = await _userDAL.GetUsers();
            return mapper.Map<List<UserDTO>>(users);
        }
        public async Task<UserDTO> GetById(int id)
        {
            var user = await _userDAL.GetById(id);
            if (user == null)
            {
                throw new NotFoundException($"User {id} not found");
            }
            return mapper.Map<UserDTO>(user);
            }
        public async Task Register(UserDTO userDTO)
        {
            // 1. בדיקת שדות חובה בסיסית
            if (string.IsNullOrWhiteSpace(userDTO.Email) || string.IsNullOrWhiteSpace(userDTO.FirstName)
                || string.IsNullOrWhiteSpace(userDTO.Phone) || string.IsNullOrWhiteSpace(userDTO.Password)
                 || string.IsNullOrWhiteSpace(userDTO.LastName))
                throw new ArgumentException("כל השדות (שם, שם משפחה, אימייל, סיסמה, טלפון) הם חובה.");

            // 2. ולידציה מחמירה לסיסמה
            if (userDTO.Password.Length < 8)
            {
                throw new ArgumentException("הסיסמה חייבת להכיל לפחות 8 תווים.");
            }

            // 3. ולידציה לטלפון (בדיקה שיש 9 או 10 ספרות בלבד)
            if (!System.Text.RegularExpressions.Regex.IsMatch(userDTO.Phone, @"^\d{9,10}$"))
            {
                throw new ArgumentException("מספר הטלפון אינו תקין. יש להזין ספרות בלבד.");
            }

            // 4. ולידציה לאימייל (מעבר ל-DataAnnotations)
            if (!userDTO.Email.Contains("@") || !userDTO.Email.Contains("."))
            {
                throw new ArgumentException("כתובת האימייל אינה תקינה.");
            }

            // 5. בדיקה אם המשתמש כבר קיים
            var existingUser = await _userDAL.GetByEmail(userDTO.Email!);
            if (existingUser != null)
            {
                throw new ConflictException($"משתמש עם האימייל {userDTO.Email} כבר קיים במערכת.");
            }

            // 6. יצירת המשתמש והצפנת הסיסמה
            var user = mapper.Map<User>(userDTO);

            // במידה וזה המשתמש הראשון במערכת או לפי לוגיקה עסקית אחרת - ניתן להגדיר כאן Role
            // כרגע הדיפולט הוא User (מוגדר ב-Constructor של המודל)

            user.Password = BCrypt.Net.BCrypt.HashPassword(userDTO.Password!);

            await _userDAL.Register(user);
        }

        public async Task<AuthUserDTO?> Login(string? email, string? password)
        {

            var user = await _userDAL.GetByEmail(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return null;
            }
            return mapper.Map<AuthUserDTO>(user);
        }

    }
}



   