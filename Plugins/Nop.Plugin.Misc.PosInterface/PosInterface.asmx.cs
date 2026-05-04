using System.Collections.Generic;
using System.Web.Services;
using System.Web.Services.Protocols;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.PosInterface.Dto;
using Nop.Plugin.Misc.PosInterface.Services;

namespace Nop.Plugin.Misc.PosInterface
{
	[WebService(Namespace = "http://nopcommerce.com/")]
	public partial class PosInterface : WebService
	{
		public AuthHeader AuthHeader { get; set; }

		PosInterfaceService posInterfaceService;

		public PosInterface()
		{
			posInterfaceService = EngineContext.Current.Resolve<PosInterfaceService>();
		}

		[WebMethod, SoapHeader("AuthHeader")]
		public WebDto ExchangeInterfaceData(PosDto data)
		{
			posInterfaceService.Authenticate(AuthHeader.Username, AuthHeader.Password);
			return posInterfaceService.ExchangeInterfaceData(data);
		}

		[WebMethod, SoapHeader("AuthHeader")]
		public bool UpdateInterfaceData(PosDto data)
		{
			posInterfaceService.Authenticate(AuthHeader.Username, AuthHeader.Password);
			return posInterfaceService.UpdateInterfaceData(data);
		}

		[WebMethod, SoapHeader("AuthHeader")]
		public bool ClearInterfaceData(List<int> changeIDs)
		{
			posInterfaceService.Authenticate(AuthHeader.Username, AuthHeader.Password);
			return posInterfaceService.ClearInterfaceData(changeIDs);
		}

		[WebMethod, SoapHeader("AuthHeader")]
		public List<PosPictureDto> GetMissingPictures(List<PosPictureDto> pictures)
		{
			posInterfaceService.Authenticate(AuthHeader.Username, AuthHeader.Password);
			return posInterfaceService.GetMissingPictures(pictures);
		}
	}

	public class AuthHeader : SoapHeader
	{
		public string Username { get; set; }
		public string Password { get; set; }
	}
}
