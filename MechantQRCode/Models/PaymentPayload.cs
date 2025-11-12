using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using System.Web.Mvc;
using static QRCoder.PayloadGenerator;

namespace MechantQRCode.Models
{
    public class PaymentPayload 
    {
        public string nomMarchant { get; set; }
        public string compteMarchant { get; set; }
        public string telMarchant { get; set; }
        public string accountToDebit { get; set; }
        public string emailMarchant { get; set; }
        public double transfertAmount { get; set; }

    }

    public class BasisTransferPayload
    {
        public string AcctFrom   { get; set; }
        public string acctTo     { get; set; }
        public int Explcode      { get; set; }
        public int RequestCode   { get; set; }
        public double Amount     { get; set; }
        public string mReference { get; set; }
    }
}