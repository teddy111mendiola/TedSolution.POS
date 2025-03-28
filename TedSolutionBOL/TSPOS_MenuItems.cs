using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_MenuItems
    {

        public long MenuItemID { get; set; }
        public long MenuCategoryID { get; set; }
        public string MenuItemCode { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int IsTopLevel { get; set; }
        public string XLocation { get; set; }
        public string YLocation { get; set; }
        public string SystemFontColor { get; set; }
        public string ImageSource { get; set; }
        public string Remarks { get; set; }
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
