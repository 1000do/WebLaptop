namespace LTShop232.Razor.VMs
{
    public class LoginVm
    {
        public string Token { get; set; } = string.Empty;   // 🔥 BẮT BUỘC
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? RoleId { get; set; }
    }


}
