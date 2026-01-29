using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KOLOK2_FINAL.Models
{
    public class AddToRoleModel
    {
        public AddToRoleModel() {
            roles = new List<string>();
        }
        public string email { get; set; }
        public string selectedRole { get; set; }
        public List<string> roles { get; set; }
    }
}