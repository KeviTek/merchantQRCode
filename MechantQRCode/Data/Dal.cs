using MechantQRCode.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MechantQRCode.Data
{
    public class Dal : IDal
    {
        private Bddcontext bddcontext;
        public Dal()
        {
            bddcontext = new Bddcontext();
        }

        //Fermer la connexion a la base de donnees avec dispose
        public void Dispose()
        {
            bddcontext.Dispose();
        }


        //Obtenir username
        public adminUser GetUsername(string user)
        {
            adminUser findUser = bddcontext.userAdmin.Where(u => u.username == user).FirstOrDefault();

            if (findUser != null)
            {

                return findUser;
            }

            return null;
        }

        public void AddMarchant(userMarchant newMarchant)
        {
            try
            {
                bddcontext.utilisateur.Add(newMarchant);

                bddcontext.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
            }

        }
    }
}