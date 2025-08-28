using LafargeAfrica.Dtos;
using LafargeAfrica.Models;

namespace LafargeAfrica.Services.Interface
{
    public interface IUserService
    {
        Task<Response<string>> Registration(UserDto userDto);
        Task<Response<string>> Login(LoginDto loginDto);
        Task<Response<List<RetrievingUserDto>>> GetAllUsers(int pageNumber = 1, int pageSize = 10);
        Task<Response<string>> ChangePassword(PasswordDto passwordDto);
        Task<Response<string>> UpdateUser(UpdateDto updateDto);
        Task<Response<string>> UpdateProfilePicture(ProfilePictureDto profilePictureDto);
        Task<Response<string>> DeleteUser(string email);

    }
}
