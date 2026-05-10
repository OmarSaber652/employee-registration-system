using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModel
{
    public class UserLoginViewModel
    {
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsRemmberMe { get; set; }

    }
}
