using Nop.Web.Framework.Mvc;

namespace Nop.Plugin.Payments.Afterpay.Models
{
	public class InstallmentModel : BaseNopModel
	{
		public string Inst1 { get; set; }
		public string Id1 { get; set; }
		public string Inst2 { get; set; }
		public string Id2 { get; set; }
		public string Inst3 { get; set; }
		public string Id3 { get; set; }
		public string Inst4 { get; set; }
		public string Id4 { get; set; }
		public string MinOrder { get; set; }
		public string MaxOrder { get; set; }
		public string LearnMore { get; set; }
		public string TandC { get; set; }
	}
}
