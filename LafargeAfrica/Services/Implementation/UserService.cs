using LafargeAfrica.Data;
using LafargeAfrica.Dtos;
using LafargeAfrica.Models;
using LafargeAfrica.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Net;


namespace LafargeAfrica.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly LafargeDbContext _context;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IJwtService _jwtService;
        private readonly ILogger<UserService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public UserService(LafargeDbContext context, ICloudinaryService cloudinary, IJwtService jwtService, ILogger<UserService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _cloudinaryService = cloudinary;
            _jwtService = jwtService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Response<string>> Registration(UserDto userDto)
        {
            try
            {
                if (userDto.Password != userDto.ConfirmPassword)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Message = "Password and Confirm Password do not match.",
                        Data = null,
                        Success = false
                    };
                }

                // Check if user with the same email already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userDto.Email && !u.IsDeleted);

                if (existingUser != null)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Message = "User with this email already exists.",
                        Data = null,
                        Success = false
                    };
                }

                // Upload profile picture to Cloudinary
                string profileImageUrl = null;
                if (userDto.ProfilePicture != null)
                {
                    profileImageUrl = await _cloudinaryService
                        .UploadImageAsync(userDto.ProfilePicture);
                }

                // Hash the password before storing it
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(userDto.Password);

                // Create new user 

                var user = new User
                {
                    FirstName = userDto.FirstName,
                    LastName = userDto.LastName,
                    Email = userDto.Email,
                    PasswordHash = hashedPassword,
                    PhoneNumber = userDto.PhoneNumber,
                    DateOfBirth = userDto.DateOfBirth,
                    Gender = userDto.Gender,
                    ProfilePicture = profileImageUrl,
                    Nationality = userDto.Nationality,
                    Role = userDto.Role,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                };

                // Save user to the database
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return new Response<string>
                {
                    StatusCode = HttpStatusCode.Created,
                    Message = "User registered successfully.",
                    Data = null,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration");

                return new Response<string>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occurred during registration.",
                    Data = null,
                    Success = false
                };
            }
        }

        public async Task<Response<string>> Login(LoginDto loginDto)
        {
            try
            {
                // Find user by email
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email && !u.IsDeleted);

                // Check if user exists
                if (user == null)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "User not found.",
                        Data = null,
                        Success = false
                    };
                }

                if (user.Email == loginDto.Email && BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    // Generate JWT token
                    var token = await _jwtService.GenerateToken(user);

                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.OK,
                        Message = "Login successful.",
                        Data = token,
                        Success = true
                    };
                }
                else
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.Unauthorized,
                        Message = "Invalid email or password.",
                        Data = null,
                        Success = false
                    };
                }
            }
            catch (Exception ex) 
            { 
                _logger.LogError(ex, "Error during user login");
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occurred during login.",
                    Data = null,
                    Success = false
                };
            }
        }

        public async Task<Response<string>> ChangePassword(PasswordDto passwordDto)
        {
            try
            {
                if (passwordDto.NewPassword != passwordDto.ConfirmPassword)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Message = "New password and confirm password do not match.",
                        Data = null,
                        Success = false
                    };
                }

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == passwordDto.Email && !u.IsDeleted);
                if (user == null)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "User not found",
                        Data = null,
                        Success = false
                    };
                }

                // Verify the old password
                if (!BCrypt.Net.BCrypt.Verify(passwordDto.OldPassword, user.PasswordHash))
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.Unauthorized,
                        Message = "Old password is incorrect",
                        Data = null,
                        Success = false
                    };
                }

                // Hash the new password
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordDto.NewPassword);
                user.UpdatedAt = DateTime.UtcNow;

                // Save changes to the database
                await _context.SaveChangesAsync();
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Password updated successfully.",
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while changing password");
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occured while changing password",
                    Data = null,
                    Success = false
                };
            }
        }


        public async Task<Response<string>> UpdateUser(int id, UpdateDto updateDto)
        {
            try
            {
                // Find user by email
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

                if (user == null)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Message = "User not found",
                        Success = false,
                        Data = null
                    };
                }

                // Mapping updated fields from UpdateDto to User entity
                user.FirstName = updateDto.FirstName;
                user.LastName = updateDto.LastName;
                user.PhoneNumber = updateDto.PhoneNumber;
                user.DateOfBirth = updateDto.DateOfBirth;
                user.Gender = updateDto.Gender;
                user.Nationality = updateDto.Nationality;
                user.Role = updateDto.Role;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return new Response<string>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "User updated successfully",
                    Success = true,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while updating user");
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occured while updating user",
                    Data = null,
                    Success = false
                };
            }
        }
        public async Task<Response<List<RetrievingUserDto>>> GetAllUsers()
        {
            try
            {
                var currentlyLoggedInUserEmail = _httpContextAccessor.HttpContext.User
                    .FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

                var currentlyLoggedInUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == currentlyLoggedInUserEmail);

                if (currentlyLoggedInUser?.Role == UserRole.User)
                {
                    return new Response<List<RetrievingUserDto>>
                    {
                        Data = null,
                        Success = false,
                        Message = "Access denied. Only Admins can retrieve all users.",
                        StatusCode = HttpStatusCode.Forbidden
                    };
                }

                var users = await _context.Users
                    .Where(u => !u.IsDeleted)
                    .OrderBy(u => u.Id)
                    .ToListAsync();

                if (!users.Any())
                {
                    return new Response<List<RetrievingUserDto>>
                    {
                        Data = null,
                        Success = false,
                        Message = "No data found",
                        StatusCode = HttpStatusCode.NotFound
                    };
                }

                var userDtos = users.Select(u => new RetrievingUserDto
                {
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    DateOfBirth = u.DateOfBirth,
                    Gender = u.Gender,
                    ProfilePicture = u.ProfilePicture,
                    Nationality = u.Nationality,
                    Role = u.Role
                }).ToList();

                return new Response<List<RetrievingUserDto>>
                {
                    Data = userDtos,
                    Success = true,
                    StatusCode = HttpStatusCode.OK,
                    Message = $"Retrieved {users.Count} users successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all users");
                return new Response<List<RetrievingUserDto>>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occurred while fetching users",
                    Data = null,
                    Success = false
                };
            }
        }


        public async Task<Response<string>> DeleteUser(string email)
        {
            try
            {
                // Find user by email
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
                if (user == null)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "User not found",
                        Data = null,
                        Success = false
                    };
                }

                // Soft delete the user instead of removing from database. Data can be useful in future.
                user.IsDeleted = true;
                await _context.SaveChangesAsync();
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "User deleted successfully.",
                    Data = null,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while deleting user");
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occured while deleting user",
                    Data = null,
                    Success = false
                };
            }
        }

        public async Task<Response<string>> UpdateProfilePicture(ProfilePictureDto profilePictureDto)
        {
            try
            {
                // Find user by email
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == profilePictureDto.Email && !u.IsDeleted);
                if (user == null)
                {
                    return new Response<string>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "User not found",
                        Data = null,
                        Success = false
                    };
                }

                // Upload new profile picture to Cloudinary
                var profileImageUrl =  _cloudinaryService
                    .UploadImageAsync(profilePictureDto.ProfilePicture).Result;

                user.ProfilePicture = profileImageUrl;
                user.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Profile picture updated successfully.",
                    Data = null,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while updating profile picture");
                return new Response<string>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occured while updating profile picture",
                    Data = null,
                    Success = false
                };
            }
        }

        public async Task<Response<RetrievingUserDto>> GetUserById(int id)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
                if (user == null)
                {
                    return new Response<RetrievingUserDto>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "User not found",
                        Data = null,
                        Success = false
                    };
                }

                var userDto = new RetrievingUserDto
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    DateOfBirth = user.DateOfBirth,
                    Gender = user.Gender,
                    ProfilePicture = user.ProfilePicture,
                    Nationality = user.Nationality,
                    Role = user.Role
                };

                return new Response<RetrievingUserDto>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "User retrieved successfully",
                    Data = userDto,
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching user by email");
                return new Response<RetrievingUserDto>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = "An error occurred while fetching user by email",
                    Data = null,
                    Success = false
                };
            }
        }

        
    }
}