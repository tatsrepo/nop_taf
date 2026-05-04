using System;

namespace Nop.Plugin.Misc.CorpQueryPlugin.Models
{
    public class CustomerQueryResult
    {
        public string CustomerNumber { get; set; }
        public string AltCode { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public double Points { get; set; }
        public string Phone { get; set; }
        public string MobileNumber { get; set; }
        public string Fax { get; set; }
        public string StreetAddress { get; set; }
        public string StreetAddress2 { get; set; }
        public string City { get; set; }
        public string ZipPostalCode { get; set; }
        //WDV008
        public int CustomerType { get; set; }
    }
}