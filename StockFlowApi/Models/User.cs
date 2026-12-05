using StockFlowApi.Common;

namespace StockFlowApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = "";
        public string Role { get; set; } = UserRole.Viewer.ToString();

        public byte[] PasswordSalt { get; set; } = new byte[0];
        public byte[] PasswordHash { get; set; } = new byte[0];

        public string FullName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
    }
}
