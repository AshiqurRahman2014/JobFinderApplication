using System;
using System.Collections.Generic;
using System.Text;

namespace JobFinder.Entities
{
    public class BaseClass
    {
        #region Properties
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        #endregion
    }
}
