using System.ComponentModel.DataAnnotations;

namespace AdminDashboard.Models.RolesView
{
    public class RoleViewModel
    {
        //public string Id { get; set; } = default!;

        [Required(ErrorMessage ="Role Name Is Required")]
        [StringLength(maximumLength:200 , ErrorMessage = "Role Name Must Be Less Than 200 Chars")]
        public string Name { get; set; } = default!;
    }
}
