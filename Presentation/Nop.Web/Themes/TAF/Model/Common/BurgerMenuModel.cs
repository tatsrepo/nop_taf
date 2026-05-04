using Nop.Web.Framework.Mvc;
using Nop.Web.Models.Catalog;
using Nop.Web.Models.Common;

namespace Nop.Web.Themes.TAF.Model.Common
{
	//WDV000
	public class BurgerMenuModel : BaseNopModel
	{
		public HeaderLinksModel headerLinksModel { get; set; }
		public TopMenuModel topMenuModel { get; set; }
	}
}