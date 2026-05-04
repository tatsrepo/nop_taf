using System;
using System.Collections;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using CookComputing.XmlRpc;
using Nop.Plugin.Misc.CorpQueryPlugin.Models;
using Nop.Services.Logging;
using TodaySoftware.Common.Ejt;
using TodaySoftware.Corp.XmlRpc;

namespace Nop.Plugin.Misc.CorpQueryPlugin.Services
{
    public class CorpQueryService
    {
        ILogger logger;
        CorpQueryPluginSettings settings;

        public CorpQueryService(ILogger logger, CorpQueryPluginSettings settings)
        {
            this.logger = logger;
            this.settings = settings;
            ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
            {
                return true; // **** Always accept
            };
        }

        public CustomerQueryResult GetCustomerFromAltCode(string altCode, int customerType)
        {
            ////for testing
            //return new CustomerQueryResult
            //{
            //    CustomerNumber = "020304010234",
            //    FirstName = "Jimmy",
            //    LastName = "Smith",
            //    DateOfBirth = DateTime.Today.AddYears(-20),
            //    Points = 100,
            //    Phone = "094204040",
            //    MobileNumber = "021212312",
            //    Fax = "091231212",
            //    EmailAddress = "jimmy.smith@su.me",
            //    AltCode = altCode,
            //    StreetAddress = "18 Alotta St",
            //    StreetAddress2 = "Glenvisa",
            //    City = "Auckland",
            //    ZipPostalCode = "10200",
            //};

            var client = new XmlRpcPosPerfectClient(0, settings.CorpAddress, true);

            if (!client.IsOnline)
                throw new Exception(client.LastError);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;  //WDV043
            var result = client.QueryData_Customer(altCode, true, customerType, true);

            if (result == null || result.Count == 0)
                return null;

            var customer = (CustomerInfoWithPurchInfo)result[0];

            return new CustomerQueryResult
            {
                CustomerNumber = customer.CUSTOMER,
                FirstName = customer.FIRSTNAME,
                LastName = customer.LASTNAME,
                DateOfBirth = customer.DATE_OF_BIRTH ?? DateTime.MinValue,
                Points = customer.PURCHASE_INFO.POINTS,
                Phone = customer.AREACODE + customer.PHONE,
                MobileNumber = customer.CELLPHONE,
                Fax = customer.FAX_AREACODE + customer.FAX,
                EmailAddress = customer.EMAIL,
                AltCode = customer.ALTER_CODE,
                StreetAddress = customer.ADDRESS,
                StreetAddress2 = customer.SUBURB,
                City = customer.CITYSTATE,
                ZipPostalCode = customer.ZIPCODE,
                //WDV008
                CustomerType = customer.CUST_TYPE,
            };
        }

        public VoucherQueryResult GetVoucherBalance(string voucherNumber, int voucherType)
        {
            ////for testing
            //return new VoucherQueryResult
            //{
            //    VoucherNumber = voucherNumber,
            //    VoucherType = voucherType,
            //    OriginalAmount = 150,
            //    RedeemedAmount = 50,
            //    RemainingAmount = 100,
            //    ExpiryDate = DateTime.Now.AddDays(500),
            //};

            var client = new XmlRpcPosPerfectClient(0, settings.CorpAddress, true);

			if (!client.IsOnline)
			{
				return new VoucherQueryResult
				{
					VoucherNumber = "CC OffLine"
				};
			}

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;  //WDV043
            ArrayList result = client.QueryData_Voucher(voucherNumber, voucherType, true);

            if (result == null || result.Count == 0)
                return null;

            var voucher = (VoucherAdd)result[0];

            return new VoucherQueryResult
            {
                VoucherNumber = voucherNumber,
                VoucherType = voucher.VOUCHERTYPE,
                OriginalAmount = (decimal)voucher.AMOUNT,
                RedeemedAmount = (decimal)Math.Abs(voucher.REDEEMEDAMOUNT),
                RemainingAmount = (decimal)(voucher.AMOUNT - Math.Abs(voucher.REDEEMEDAMOUNT)),
                ExpiryDate = voucher.EXPIRYDATE,
            };
        }

		//WDV030 TAS# 220233 - Auto unsubscribe for emails
		public bool UnsubscribeCustomer(string emladdr, string from, string posid, string cardnumber)
		{
			int opt;

			if (!Int32.TryParse(from, out opt))
				opt = 0;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;  //WDV043
            var client = new XmlRpcPosPerfectClient(0, settings.CorpAddress, true);
			XmlRpcStruct data = new XmlRpcStruct();
			data.Add("CUSTOMER", posid == null ? "" : posid);
			data.Add("EMAIL", emladdr);
			data.Add("ALTER_CODE", cardnumber == null ? "" : cardnumber);
			data.Add("OPTNO", opt);
			data.Add("OPTVALUE", false);
			var result = client.SendData(0, "CustomerEmailOptInOut", new object[] { data });
			return result != null;
		}
	}
}