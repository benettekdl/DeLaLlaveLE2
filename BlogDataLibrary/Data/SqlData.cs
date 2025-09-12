using BlogDataLibrary.Database;
using BlogDataLibrary.Models;
using System.Linq; 
using System.Threading.Tasks;

namespace BlogDataLibrary.Data
{
    public class SqlData
    {
        private readonly ISqlDataAccess _db;
        private readonly string connectionStringName = "Default";

        public SqlData(ISqlDataAccess db)
        {
            _db = db;
        }

        public Task Register(UserModel user)
        {
            return _db.SaveData(
                "spUsers_Register",
                new { user.UserName, user.FirstName, user.LastName, user.Password },
                connectionStringName);
        }

        public async Task<UserModel?> Authenticate(string userName, string password)
        {
            var results = await _db.LoadData<UserModel, dynamic>(
                "spUsers_Authenticate",
                new { UserName = userName, Password = password },
                connectionStringName);

            return results.FirstOrDefault();
        }

        public Task AddPost(PostModel post)
        {
            return _db.SaveData(
                "spPosts_Insert",
                new { post.UserId, post.Title, post.Content },
                connectionStringName);
        }

        public Task<List<ListPostModel>> GetAllPosts()
        {
            return _db.LoadData<ListPostModel, dynamic>(
                "spPosts_GetAll",
                new { },
                connectionStringName);
        }

        public async Task<PostModel?> GetPostById(int id)
        {
            var results = await _db.LoadData<PostModel, dynamic>(
                "spPosts_GetById",
                new { Id = id },
                connectionStringName);

            return results.FirstOrDefault();
        }
    }
}

