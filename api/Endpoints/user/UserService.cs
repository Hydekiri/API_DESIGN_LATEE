using api.Endpoints.user.dto;
using System.Collections.Generic;
using api.Endpoints.dto;

namespace api.Endpoints.user
{
    public interface IUserService
    {
        UserResponse GetById(string id);
        IEnumerable<UserResponse> List();
        UserResponse Create(UserRequest request);
        bool Update(string id, UpdateUserRequest request);
        bool Delete(string id);
        bool ToggleStatus(string id);
    }

    public class UserService : IUserService
    {
        public UserResponse GetById(string id)
        {
            return new UserResponse
            {
                Id = id,
                SSN = "123-45-6789",
                Role = Role.Leaner,
                Email = "user@example.com",
                Name = "John Doe",
                Phone = "0123456789",
                Gender = "Male",
                Birthday = System.DateOnly.FromDateTime(System.DateTime.UtcNow.AddYears(-30)),
                Address = "Unknown",
                AID = null,
                EID = null,
                LID = null
            };
        }

        public IEnumerable<UserResponse> List()
        {
            return new[] { GetById("1"), GetById("2") };
        }

        public UserResponse Create(UserRequest request)
        {
            return new UserResponse
            {
                Id = System.Guid.NewGuid().ToString(),
                SSN = request.SSN,
                Role = request.Role,
                Email = request.Email,
                Name = request.Name,
                Phone = request.Phone,
                Gender = request.Gender,
                Birthday = request.Birthday,
                Address = request.Address,
                AID = request.AID,
                EID = request.EID,
                LID = request.LID
            };
        }

        public bool Update(string id, UpdateUserRequest request)
        {
            // TODO: implement update
            return true;
        }

        public bool Delete(string id)
        {
            // TODO: implement delete
            return true;
        }

        public bool ToggleStatus(string id)
        {
            // TODO: implement toggle
            return true;
        }
    }
}
