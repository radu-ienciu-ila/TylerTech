using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Security;
using System.Web;
using System.Web.Configuration;
using TylerTech.TTService;

namespace TylerTech.Models
{
    public class MAService
    {
        public void Openservice()
        {
            TTService.TransactionClient transactionClient = new TTService.TransactionClient();

            transactionClient.ChannelFactory.Endpoint.Behaviors.Remove<System.ServiceModel.Description.ClientCredentials>();
            transactionClient.ChannelFactory.Endpoint.Behaviors.Add(new CustomCredentials());
            transactionClient.ClientCredentials.UserName.UserName = WebConfigurationManager.AppSettings["CAMAusername"];
            transactionClient.ClientCredentials.UserName.Password = WebConfigurationManager.AppSettings["CAMAPassword"];

            transactionClient.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication = new X509ServiceCertificateAuthentication();
            transactionClient.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication.CertificateValidationMode = X509CertificateValidationMode.None;
           // TransactionSubmitResponse r = new TransactionSubmitResponse();

            
        }
    }
}