using AdminDashboard.Models.RolesView;
using System.ComponentModel.DataAnnotations;

namespace AdminDashboard.Models.UserView
{
    public class UserRoleViewModel
    {

        [Display(Name ="User Id")]
        public string UserId { get; set; }
        public string UserName { get; set; }

        public List<UpdateRoleViewModel> Roles { get; set; }
    }
}
