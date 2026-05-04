using Nop.Web.Framework.Mvc;

namespace Nop.Web.Models.Common
{
    //WDV000 - Add AdminLinkModel 
    public partial class HeaderLinksModel : BaseNopModel
    {
        public string ImpersonatedCustomerEmailUsername { get; set; }
        public bool IsCustomerImpersonated { get; set; }
        public bool DisplayAdminLink { get; set; }
        public bool CompareProductsEnabled { get; set; }
        public int CompareProductsItems { get; set; }

        //WDV008
        //public bool IsHealthPro{ get; set; }
    }
}