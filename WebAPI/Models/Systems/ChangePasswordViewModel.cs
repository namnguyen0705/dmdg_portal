namespace WebAPI.Models.Systems
{
    public class ChangePasswordViewModel
    {
        public string Id { set; get; }
        public string UserName { set; get; }
        public string CurrentPassword { set; get; }
        public string Password { set; get; }
    }
}