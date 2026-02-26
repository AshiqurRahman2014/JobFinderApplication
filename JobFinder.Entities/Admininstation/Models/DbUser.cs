using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobFinder.Entities.Admininstation.Models
{
    [Index(nameof(UserName), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class DbUser : BaseClass
    {
        #region Properties

        public int Id { get; set; }
        public int RoleId { get; set; }
        public string? DisplayName { get; set; }
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public bool ProfileCompleted { get; set; }
        public bool IsLock { get; set; }
        #endregion
    }
}
