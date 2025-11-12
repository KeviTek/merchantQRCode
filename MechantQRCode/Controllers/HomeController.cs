using MechantQRCode.Data;
using MechantQRCode.Models;
using Microsoft.Win32;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using QRCoder;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Windows;
using static QRCoder.PayloadGenerator;

namespace MechantQRCode.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Index()
        {
          
            return View();
        }

        public ActionResult Succes()
        {

            ViewBag.Message = "Your application description page.";

            return View();
        }
   




        public ActionResult Paiement(string pay , string compteMarchant , string emailMarchant , string telMarchant , string accountToDebit)
        {

            string nom = pay;
            //Déclaration de la variable SqlCommand.

            SqlConnection oConnexion = new SqlConnection();
            oConnexion.ConnectionString = "Data Source=10.0.0.56,1433;Initial Catalog=MerchantQRCode;User ID=sa;Password=sapassword4$;Integrated Security=False;MultipleActiveResultSets=True;Application Name=EntityFrameworkMUE";

            oConnexion.Open();

      
            string requete = "  SELECT * FROM utilisateur WHERE gu_id = '" + nom+ "'"; // ta requête

            SqlCommand cmd = new SqlCommand(requete, oConnexion);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.ExecuteNonQuery();
            SqlDataReader reader = cmd.ExecuteReader();

            PaymentPayload paymentPayload = new PaymentPayload();

            //string accountNumber = "";

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    paymentPayload = new PaymentPayload
                    {
                        compteMarchant = Convert.ToString(reader["numCompte"]),
                        nomMarchant = Convert.ToString(reader["nom"]),
                        emailMarchant = Convert.ToString(reader["email"]),
                        telMarchant = Convert.ToString(reader["tel"]),
                        accountToDebit = accountToDebit
                        //accountToDebit = url1Encrypted
                    };
                }
            }
            else
            {
                Console.WriteLine("No rows found.");
            }
            reader.Close();

            ViewBag.compte = paymentPayload.compteMarchant;
            ViewBag.accounttodebit = paymentPayload.accountToDebit;
            ViewBag.marchant = paymentPayload.nomMarchant;
            ViewBag.email = paymentPayload.emailMarchant;
            ViewBag.tel = paymentPayload.telMarchant;

            return View();
        }

        public ActionResult Connexion(FormCollection seConnecter)
        {
            IDal dal = new Dal();

            adminUser useradmin = dal.GetUsername(seConnecter["user"]);

            if(useradmin != null)
            {
                var ldapAddress = "LDAP://192.168.20.9";
                try
                {
                    DirectoryEntry entry = new DirectoryEntry(ldapAddress, seConnecter["user"], seConnecter["pass"]);
                    DirectorySearcher searcher = new DirectorySearcher(entry);

                    searcher.Filter = ("(anr=" + seConnecter["user"] + ")");
                    SearchResult result = searcher.FindOne();

                    if (!(result == null))
                    {
                        Session["user2"] = useradmin;
                        if (Session["last_link_visited"] != null)
                        {
                            return Redirect(Session["last_link_visited"].ToString());
                        }
                        else if (Session["user2"] != null)
                        {
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            return RedirectToAction("Login");
                        }
                    }

                    return View("Login");

                }
                catch (Exception ex)
                {
                    ViewBag.MessageError = "Mot de passe incorrect . Veuillez réessayer";
                    return View("Login");
                }
            }
            else
            {
                ViewBag.MessageError = "Mot de passe incorrect . Veuillez réessayer";
                return View("Login");
            }



        }

        public ActionResult Generer(FormCollection creer)
        {
            Guid g = Guid.NewGuid();

            string compteMarchant = /*creer["compte"]*/ ConfigurationManager.AppSettings["Acct_Credit"].ToString();
            string nomMarchant = creer["marchant"];
            string emailMarchant = creer["email"];
            string telMarchant = creer["numero"];

            userMarchant newMarchant = new userMarchant();

            newMarchant.nom = nomMarchant;
            newMarchant.numCompte = compteMarchant;
            newMarchant.email = emailMarchant;
            newMarchant.tel = telMarchant;
            newMarchant.gu_id = g;

            IDal dal = new Dal();
            dal.AddMarchant(newMarchant);

            //generer QRCode

            string url = $"/Home/Paiement?pay={g}";

            Url generator1 = new Url("10.0.0.56/MechantQRCode/MechantQRCode" + url);

            string payload2 = generator1.ToString();

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload2, QRCodeGenerator.ECCLevel.L);
            QRCode qrCode = new QRCode(qrCodeData);

           using(MemoryStream ms = new MemoryStream())
            {
                using(Bitmap bitmap = qrCode.GetGraphic(20))
                {
                    bitmap.Save(ms, ImageFormat.Png);
                    ViewBag.CodeQr = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return View("Index");
        }

        public ActionResult LogOut()
        {
            Session.Clear();
            Session.Abandon();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            try
            {
                Session.Abandon();
                FormsAuthentication.SignOut();
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Buffer = true;
                Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
                Response.Expires = -1000;
                Response.CacheControl = "no-cache";
                //Response.Redirect("login.aspx", true);
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
            //Response.Redirect("Accueil");
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            Response.AppendHeader("Refresh", "Login");
            return RedirectToAction("Login");
        }


        //private async Task<string> RunBasisPaymentTask(PaymentPayload Payment)
        //{
        //    string TransactionDate = String.Format(DateTime.Now.ToString("yyyy-MMM-dd"));

        //    using (var client = new HttpClient())
        //    {

        //        client.BaseAddress = new Uri("https://ebank.gtbankci.com/KioskApp_Dev_Test/");
        //        client.DefaultRequestHeaders.Accept.Clear();
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


        //        var BasisTransferPayload = new BasisTransferPayload()
        //        {
        //            AcctFrom    = ConfigurationManager.AppSettings["Acct_Credit"].ToString(),
        //            acctTo      = Payment.accountToDebit,
        //            Explcode    = 102,
        //            RequestCode = 32,
        //            Amount      = Payment.transfertAmount,
        //            mReference  = "Qr code Payment"
        //        };

        //        var basisTransferConverted = new StringContent(JsonConvert.SerializeObject(BasisTransferPayload), Encoding.UTF8, "application/json");

        //        var BasisResponce = await client.PostAsync("api/Transfert/BasisTransfer", basisTransferConverted);

        //        if (BasisResponce.IsSuccessStatusCode)
        //        {
        //            return BasisResponce.Content.ToString();
        //        }

        //        return "";
        //    }
        //}


        /****   Generer OTP ******/
        public void  GenerateOtp()
        {
            string Otpdone = "done";

            ViewBag.otp = Otpdone;

    
        }

        public ActionResult Payer(FormCollection creation)
        {

            /****   Variable declaration ******/

            string accountMerchant = /*creation["compte"] */ConfigurationManager.AppSettings["Acct_Credit"].ToString();
            string nameMerchant    = creation["marchant"];
            string emailMerchant   = creation["email"];
            string numberMerchant  = creation["numero"];
            string accounttoDebit  = creation["compteDebite"];
            string amount          = creation["montant"];

            /****   Paiement Via API ******/

            var client = new RestClient("http://10.0.0.56/KioskApp_Dev_Test/api/PaymentQRCode/InitPaymentQRCode");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");

            var body = @"{
" + "\n" +
            $@"    ""AcctFrom"": ""{accountMerchant}"",
" + "\n" +
            $@"    ""acctTo"": ""{accounttoDebit} "",
" + "\n" +
            $@"    ""Explcode"":""{102}"",
" + "\n" +
            $@"    ""RequestCode"": ""{32}"",
" + "\n" +
            $@"    ""Amount"": ""{amount}"",
" + "\n" +
            $@"    ""mReference"":""Payment by QRCode""
" + "\n" +
            @"}";

            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            return View("Succes");


        }

        public ActionResult SaveFile()
        {

            // Displays a SaveFileDialog so the user can save the Image

                //string initialDIR = @"C:\Desktop\";
                //var dialog = new SaveFileDialog();
                //dialog.InitialDirectory = initialDir;
                //dialog.Filter = "JPeg Image|*.jpg|Bitmap Image|*.bmp|Gif Image|*.gif";

                //if (dialog.ShowDialog() == DialogResult.OK)
                //{
                //    pictureBox.Image.Save(dialog.FileName);
                //}


            return RedirectToAction("Index");
        }

        
    }
}