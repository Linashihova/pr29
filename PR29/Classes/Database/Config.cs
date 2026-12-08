using Microsoft.EntityFrameworkCore;

namespace PR29.Classes.Database
{
    public class Config
    {
        public static readonly string connection = "server=localhost;uid=root;pwd=;database=pr29;";
        public static MySqlServerVersion version = new MySqlServerVersion(new Version(8, 0, 11));
    }
}
