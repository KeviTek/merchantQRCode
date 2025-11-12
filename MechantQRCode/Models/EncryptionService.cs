using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MechantQRCode.Models
{
    public class EncryptionService
    {
       

        public string DecryptString(string encryptedData)
        {

            try
            {
                return Utils.Utils.Decrypt(encryptedData);
            }
            catch (Exception ex)
            {
                ////client.TrackException(ex);
                return null;
            }
        }

        public string DecryptStringNew(string encryptedData)
        {

            try
            {
                return Utils.Utils.DecryptNew(encryptedData);
            }
            catch (Exception ex)
            {
                ////client.TrackException(ex);
                return null;
            }
        }

    }

}