using MechantQRCode.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MechantQRCode.Data
{
    interface IDal : IDisposable
    {
        //Recuperer les admin
        adminUser GetUsername(string user);

        //Ajouter Marchant
        void AddMarchant(userMarchant newMarchant);
    }
}