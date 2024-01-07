using Grpc.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing;
using System.IdentityModel.Protocols.WSTrust;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Security;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using System.Xml;
using System.Xml.Linq;
using TylerTech.Models;
using TylerTech.TTService;
using static System.Net.Mime.MediaTypeNames;
using Newtonsoft.Json.Linq;
using System.Web.UI.WebControls;
using System.Reflection;
using Microsoft.Ajax.Utilities;
using System.Data.Common;
using System.Collections;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using System.Net.Http.Formatting;
using System.Web.Http.Results;
using System.Runtime.InteropServices;
using System.Web.Http.Cors;
using System.Numerics;
using System.Diagnostics;
using RestSharp;
using System.Net.Http.Headers;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Threading.Tasks;
using System.Threading;
using System.Web.UI;

//using System.Web.UI.WebControls;

namespace TylerTech.Controllers
{
    public class Loadtoken
    {
        public string token { get; set; }
    }
    public class EWmessage
    {

        public string updatetype { get; set; }
        public string messagetype { get; set; }
        public string messagetext { get; set; }
    }

    public class CardLLine
    {

        public string dataV { get; set; }
        public string targetC { get; set; }
        public string rokPK { get; set; }
    }

    public class UploadDatumV2

    { 
    public int? insertedID { get; set; }
    public int statusID { get; set; }
    public string hashCode { get; set; }
    public string TargetTable { get; set; }
    public string TargetColumn { get; set; }
    public string TargetColumnType { get; set; }
    public string DataValue { get; set; }
    public string DataValue_old { get; set; }
    public string TargetFilter { get; set; }
    public string RowPKFilter { get; set; }
    public string RowOperation { get; set; }
    public string ItemOperation { get; set; }
    public string UpdateType { get; set; }
    public string ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public UploadDatumV2()
    {
        insertedID = null;
        statusID = 0;
        hashCode = "";
         
    }
    public string Get8CharacterMD5Hash()
    {
        string rtnHash = "";

        string val = "";
        if (TargetTable != null && TargetTable != "")
            val += TargetTable;
        if (TargetColumn != null && TargetColumn != "")
            val += TargetColumn;
        if (TargetColumnType != null && TargetColumnType != "")
            val += TargetColumnType;
        if (DataValue != null && DataValue != "")
            val += DataValue;
        if (DataValue_old != null && DataValue_old != "")
            val += DataValue_old;
        if (TargetFilter != null && TargetFilter != "")
            val += TargetFilter;
        if (RowPKFilter != null && RowPKFilter != "")
            val += RowPKFilter;
        if (RowOperation != null && RowOperation != "")
            val += RowOperation;
        if (ItemOperation != null && ItemOperation != "")
            val += ItemOperation;
        if (UpdateType != null && UpdateType != "")
            val += UpdateType;
        //add the IASWORK IASWORLD to hash
            val += WebConfigurationManager.AppSettings["Enviroment"];
        using (var md5 = MD5.Create())
        {
            Byte[] encodedBytes = md5.ComputeHash(ASCIIEncoding.Default.GetBytes(val));
            rtnHash = BitConverter.ToString(encodedBytes, 0, 8).Replace("-", "");
        }

        return rtnHash;
    }
}

public class UploadMediaV2
{
    public int? insertedID { get; set; }
    public int statusID { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime ModifiedDate { get; set; }
    public string hashCode { get; set; }
    public string TargetTable { get; set; }
    public string TargetColumn { get; set; }
    public string TargetColumnType { get; set; }
    public string DataValue { get; set; }
    public string DataValue_old { get; set; }
    public string TargetFilter { get; set; }
    public string RowPKFilter { get; set; }
    public string RowOperation { get; set; }
    public string ItemOperation { get; set; }
    public string UpdateType { get; set; }

    // 5 extra fields for media
    public string DescType { get; set; }
    public string DescString { get; set; }
    public string DescNote { get; set; }
    public string ImageData { get; set; }
    public string IsSketch { get; set; }
    public string Url { get; set; }
        public UploadMediaV2()
    {
        insertedID = null;
        statusID = 0;
        hashCode = "";
    }
    public string Get8CharacterMD5Hash()
    {
        string rtnHash = "";

        string val = "";
        if (TargetTable != null && TargetTable != "")
            val += TargetTable;
        if (TargetColumn != null && TargetColumn != "")
            val += TargetColumn;
        if (TargetColumnType != null && TargetColumnType != "")
            val += TargetColumnType;
        if (DataValue != null && DataValue != "")
            val += DataValue;
        if (DataValue_old != null && DataValue_old != "")
            val += DataValue_old;
        if (TargetFilter != null && TargetFilter != "")
            val += TargetFilter;
        if (RowPKFilter != null && RowPKFilter != "")
            val += RowPKFilter;
        if (RowOperation != null && RowOperation != "")
            val += RowOperation;
        if (ItemOperation != null && ItemOperation != "")
            val += ItemOperation;
        if (UpdateType != null && UpdateType != "")
            val += UpdateType;

        // 5 Extra for media
        if (DescType != null && DescType != "")
            val += DescType;
        if (DescString != null && DescString != "")
            val += DescString;
        if (DescNote != null && DescNote != "")
            val += DescNote;
        if (ImageData != null && ImageData != "")
            val += ImageData;
        if (IsSketch != null && IsSketch != "")
            val += IsSketch;

        using (var md5 = MD5.Create())
        {
            Byte[] encodedBytes = md5.ComputeHash(ASCIIEncoding.Default.GetBytes(val));
            rtnHash = BitConverter.ToString(encodedBytes, 0, 8).Replace("-", "");
        }

        return rtnHash;
    }
}
    public class Document
    {
        public string Id { get; set; }
        public string Filename { get; set; }
        public int Size { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public int Rank { get; set; }
        public Dictionary<string, object> Fields { get; set; }
        public string EdmsDownloadUrl { get; set; }
        public string DocumentTypeName { get; set; }
        public Document()
        {
            Fields = new Dictionary<string, object>();
        }
    }


    public class ilaUploadV2
{
    public int? insertedID { get; set; }
    public int statusID { get; set; }
    public string hashCode { get; set; }
    public string propertyID { get; set; }
    public string userExternalID { get; set; }
    public string userName { get; set; }
    public string hasSkecth { get; set; }
    public UploadDatumV2[] data { get; set; }
    public UploadMediaV2[] media { get; set; }


    public ilaUploadV2()
    {
        propertyID = "";
        userName = "";
        insertedID = null;
        statusID = 0;
        hashCode = "";
        hasSkecth = "";
    }
    public string Get8CharacterMD5Hash()
    {
        string rtnHash = "";
        string val = "";
        if (propertyID != null && propertyID != "")
            val += propertyID;
        if (userName != null && userName != "")
            val += userName;

        // Data items
        foreach (UploadDatumV2 di in data)
        {
            val += di.Get8CharacterMD5Hash();
        }

        // Media items
        foreach (UploadMediaV2 mi in media)
        {
            val += mi.Get8CharacterMD5Hash();
        }

        using (var md5 = MD5.Create())
        {
            Byte[] encodedBytes = md5.ComputeHash(ASCIIEncoding.Default.GetBytes(val));
            rtnHash = BitConverter.ToString(encodedBytes, 0, 8).Replace("-", "");
        }

        return rtnHash;
    }
}


public class TTController : ApiController
    {
        public HttpResponseMessage Get()
        {
            return Request.CreateResponse(HttpStatusCode.OK, "I am alive from TTController.");
        }

        string xmlString = null;
        string errorPK = null;
        int checkLoadImage=0;
        string response = string.Empty;
        string responsejson = "{"; //stores errors/warnings json

        //string IsLocked = null;
        [HttpOptions]
        [HttpPost]
        [Route("api/update")]
        public HttpResponseMessage Post()
        {

            ilaUploadV2 requestUploadV2 = new ilaUploadV2();
            // Get the request body (JSON)
            
            var httpRequest = System.Web.HttpContext.Current.Request;
            string requestBody = string.Empty;
            try
            {
                requestBody = GetDocumentContents(httpRequest);
                string sss = string.Empty; ;
            }
            catch (Exception ex)
            {
                // request body failed
                return Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }

            // If there is no request body
            if (requestBody == string.Empty)
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Missing request body.");

            //// Extracting parameters from the JSON
            //Dictionary<string, Dictionary<string, string>> successMessages = new Dictionary<string, Dictionary<string, string>>();
            //try
            //{

                //  XmlTextWriter writer = new XmlTextWriter("product.xml", System.Text.Encoding.UTF8);
                var stream1 = new MemoryStream();
                var writer1 = XmlWriter.Create(stream1);
                // Get the object
                ilaUploadV2 requestUpload = JsonConvert.DeserializeObject<ilaUploadV2>(requestBody);
                requestUploadV2 = ConvertRequestUploadToV2(requestUpload);

            // Upload the JSON and log the updates into DataBase
            LogUploadUpdatesV2(requestUploadV2, requestBody);

            // If all the data items have been uploaded before, return the service
            if (requestUploadV2.statusID == 100)
                {
                    responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Update", "-", "All the data items were uploaded before, no need to upload again.");
                    responsejson += "}";
                    var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                    return response1;
                }
            // upload Images when there is no data
            if (requestUploadV2.data.Length == 0)
            {
                if (requestUploadV2.media.Length > 0 && requestUploadV2.hasSkecth == "0")
                {
                    // Upload Images
                    LoadImage(requestUploadV2);

                    // Update the CAMA JSON status when there are only images no data
                    string ConnectionString2 = WebConfigurationManager.ConnectionStrings["dbCAMA"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(ConnectionString2))
                    {
                        connection.Open();
                        UpdateCAMAUploadV2Status(requestUploadV2.insertedID, connection);
                    }
                    if (checkLoadImage == 0)
                    {
                        responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Update", "-", "All images were uploaded before, no need to upload again.");
                        responsejson += "}";
                        var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                        response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                        return response1;
                    }
                    else
                    {
                        responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Image", "-", "Image(s) loaded");
                        responsejson += "}";
                    
                    var response1 = new HttpResponseMessage(HttpStatusCode.OK);
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                    return response1;
                    }
                }
            }
            TTService.TransactionClient transactionClient = new TTService.TransactionClient();

            transactionClient.ChannelFactory.Endpoint.Behaviors.Remove<System.ServiceModel.Description.ClientCredentials>();
            transactionClient.ChannelFactory.Endpoint.Behaviors.Add(new CustomCredentials());
            transactionClient.ClientCredentials.UserName.UserName = WebConfigurationManager.AppSettings["CAMAusername"];
            transactionClient.ClientCredentials.UserName.Password = WebConfigurationManager.AppSettings["CAMAPassword"];

            //transactionClient.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication = new X509ServiceCertificateAuthentication();
            //transactionClient.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication.CertificateValidationMode = X509CertificateValidationMode.None;

            TransactionSubmitResponse r = new TransactionSubmitResponse();

            //string response = string.Empty;
            //string responsejson = "{"; //stores errors/warnings json

            //List<EWmessage> errorsWarnings = new List<EWmessage>();

            try
            {

                //Check if the record is locked with a different Transactio ID
                TransactionGetRequest req = new TransactionGetRequest();
                req.TaxYear = int.Parse(WebConfigurationManager.AppSettings["TAXYR"]);
                req.Jurisdiction = WebConfigurationManager.AppSettings["JUR"];
                req.TransactionName = WebConfigurationManager.AppSettings["TRANS_NAME"];
                req.IncludeDeactivatedRecords = true;
                req.IncludeHistoryRecords = false;
                req.SubjectId = requestUploadV2.propertyID.ToString();

                string returnXml = transactionClient.GetTransactionXml(req);

                int pFrom = returnXml.IndexOf("<TRANS_ID>") + "<TRANS_ID>".Length;
                int pTo = returnXml.LastIndexOf("</TRANS_ID>");
                String result = returnXml.Substring(pFrom, pTo - pFrom);

                //String result = TTServiceCall(requestUploadV2.propertyID, "trans_id", "0", "0", "0");
                if (result.ToString() != "0")
                {
                    responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Record", "-", "This record is locked with Transactio ID: " + result.ToString());
                    responsejson += "}";
                    var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                    return response1;
                }

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xmlString.ToString());
                if (WebConfigurationManager.AppSettings["saveXml"].ToString() == "1")
                { 
                    xmlDoc.Save(HttpContext.Current.Server.MapPath("~/testXML.xml"));
                }

                //Validate the XML against CANA before COMMIT
                r = transactionClient.ValidateTransactionXml(xmlDoc.OuterXml);
              //  string ext =r.ExtensionData();
                //If no Errors and Warnings COMMIT
                //if ((r.Errors.Length == 0) && (r.Warnings.Length <= 1)) 
  
                if ((r.Errors.Length == 0))
                {
                    r = transactionClient.SubmitTransactionXml(xmlDoc.OuterXml.ToString(), TTService.TransactionSubmitMode.Commit);
                    responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Commit", "-", "Succsesful transaction: Transactio ID: " + r.TransactionId.ToString());
                    responsejson += "}";

                    // Upload Images
                    LoadImage(requestUploadV2);


                    // Update the CAMA JSON status only when transaction is commited
                    string ConnectionString2 = WebConfigurationManager.ConnectionStrings["dbCAMA"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(ConnectionString2))
                    {
                        connection.Open();
                        UpdateCAMAUploadV2Status(requestUploadV2.insertedID, connection);
                    }


                    var response1 = new HttpResponseMessage(HttpStatusCode.OK);
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                    return response1;
                }
                //create Errors and Warnings list 
                else
                {
                     int i = 1;
                  //   int j = 1;
                    if (r.Errors.Length > 0)
                    {
                        foreach(string err in r.Errors)
                        { 
                            responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Validation" +i.ToString(), "Errors", err.ToString());
                            //if ((r.Errors.Length -i) >0 || r.Warnings.Length > 1) { responsejson += ","; }
                            if ((r.Errors.Length - i) > 0) { responsejson += ","; }
                            i++;
                        }
                    }
                    // There is no need to show warnings
                    //if (r.Warnings.Length > 1)
                    //{
                    //    foreach (string warn in r.Warnings)
                    //    {
                    //          responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Validation"+i.ToString(), "Warnings", warn.ToString());
                    //          if (r.Warnings.Length > j) { responsejson += ","; }
                    //          i++;
                    //          j++;
                    //    }
                    //}
                    responsejson += "}";

                    var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest); 
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json"); 
                    return response1;
                }
            }
            catch (Exception ex)
            {
                var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);

                if (!String.IsNullOrEmpty(errorPK))
                {
                    response1.Content = new StringContent(errorPK, Encoding.UTF8, "application/json");
                    return response1;
                }
                else
                {
                    responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "-", "Validation", "One or more entries didn't pass CAMA validations. Please review your entries.");
                    responsejson += "}";

                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                    return response1;
            }

        }
        }
 
        public ilaUploadV2 ConvertRequestUploadToV2(ilaUploadV2 requestUpload)
        {
            ilaUploadV2 rtnRequestUploadV2 = new ilaUploadV2();

            rtnRequestUploadV2.insertedID = null;
            rtnRequestUploadV2.statusID = 0;
            rtnRequestUploadV2.hashCode = "";
            rtnRequestUploadV2.propertyID = requestUpload.propertyID;
            rtnRequestUploadV2.userName = requestUpload.userName;
            rtnRequestUploadV2.userExternalID = requestUpload.userExternalID;

            StringWriter sw = new StringWriter();
            XmlTextWriter writer = new XmlTextWriter(sw);

            writer.WriteStartDocument(true);
            writer.WriteStartElement("PRC");
            writer.WriteAttributeString("version","1.2");
            writer.WriteStartElement("INFO");
            writer.WriteStartElement("TRANS_NAME");
            writer.WriteString(WebConfigurationManager.AppSettings["TRANS_NAME"]);
            writer.WriteEndElement();
            writer.WriteStartElement("JUR");
            writer.WriteString(WebConfigurationManager.AppSettings["JUR"]);
            writer.WriteEndElement();
            writer.WriteStartElement("TAXYR");
            writer.WriteString(WebConfigurationManager.AppSettings["TAXYR"]);
            writer.WriteEndElement();
            writer.WriteStartElement("PARID");
            writer.WriteString(requestUpload.propertyID);
            writer.WriteEndElement();
            writer.WriteStartElement("PARAMETERS");
            writer.WriteStartElement("JUR");
            writer.WriteString(WebConfigurationManager.AppSettings["JUR"]);
            writer.WriteEndElement();
            writer.WriteStartElement("TAXYR");
            writer.WriteString(WebConfigurationManager.AppSettings["TAXYR"]);
            writer.WriteEndElement();
            writer.WriteStartElement("PARID");
            writer.WriteString(requestUpload.propertyID);
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteStartElement("PROPERTY");

            string TGCTable = string.Empty;
            string CAIDold = string.Empty;
            string LLINEold = string.Empty;
            string RowOperatioOld = string.Empty;
            string LLINE = string.Empty;
            string CARDold = string.Empty;
            string CARD = string.Empty;
            string COMMNO = string.Empty;
            string COMMNOold = string.Empty;
            string pkline = string.Empty;
            // Add data items
            List <UploadDatumV2> dataItemsV2 = new List<UploadDatumV2>();
           
            foreach (UploadDatumV2 dataItem in requestUpload.data.Where(v => (v.TargetTable != "BypassCAMAUpdate")).OrderBy(x => x.RowOperation).ThenBy(y => y.TargetTable).ThenBy(z => z.RowPKFilter).ToList())
            {
                UploadDatumV2 newDataItemV2 = new UploadDatumV2();
              
                //create variable for PKfilters
                string PCAID = string.Empty;
                string CAID = string.Empty;
                string IASW_ID = string.Empty;
                string COMNTNO = string.Empty;
                string CODE = string.Empty;


                if (String.IsNullOrEmpty(dataItem.RowPKFilter))
                {
                    if (dataItem.TargetColumn == "lline")
                    { pkline += dataItem.DataValue_old.ToString();
                        if (!String.IsNullOrEmpty(pkline)) { pkline += ", "; }
                        //pkline = pkline.Remove(pkline.Length - 1);
                    }

                    errorPK = "{" + string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Record", "-", "Missing RowPKFilter data for line(s) " + pkline + ". Please remove the line(s) from the list before submiting.") + "}";
                }
                else
                {
                    foreach (string line in dataItem.RowPKFilter.Split(new string[] { "~" }, StringSplitOptions.None))
                    {
                        //extract CARD and LLINE from array based of full RowPkfilter - for inserts only

                        string rowpk = dataItem.RowPKFilter;
                        var LLINEfrompk = requestUpload.data.Select(x => new { x.DataValue, x.TargetColumn, x.RowPKFilter }).Where(x => (x.TargetColumn == "lline" && x.RowPKFilter == rowpk)).ToArray();
                        var CARDfrompk = requestUpload.data.Select(x => new { x.DataValue, x.TargetColumn, x.RowPKFilter }).Where(x => (x.TargetColumn == "card" && x.RowPKFilter == rowpk)).ToArray();
                        var COMMNOfrompk = requestUpload.data.Select(x => new { x.DataValue, x.TargetColumn, x.RowPKFilter }).Where(x => (x.TargetColumn == "comntno" && x.RowPKFilter == rowpk)).ToArray();

                        if (LLINEfrompk.Length > 0) { LLINE = LLINEfrompk[0].DataValue.ToString(); }
                        if (CARDfrompk.Length > 0) { CARD = CARDfrompk[0].DataValue.ToString(); }
                        if (COMMNOfrompk.Length > 0) { COMMNO = COMMNOfrompk[0].DataValue.ToString(); }

                        foreach (string subline in line.Split(new string[] { " and " }, StringSplitOptions.None))
                        {
                            List<String> PKFilters;
                            PKFilters = subline.Split(new string[] { "=" }, StringSplitOptions.None).ToList();

                            if (PKFilters[0].ToString() != null && PKFilters[0].ToString() != "")
                            {
                                switch (PKFilters[0].ToString())
                                {
                                    case "PCAID":
                                        PCAID = PKFilters[1].ToString();
                                        break;
                                    case "CAID":
                                        CAID = PKFilters[1].ToString();
                                        break;
                                    case "IASW_ID":
                                        IASW_ID = PKFilters[1].ToString();
                                        break;
                                    case "COMNTNO":
                                        COMNTNO = PKFilters[1].ToString();
                                        break;
                                    case "CODE":
                                        CODE = PKFilters[1].ToString();
                                        break;
                                    case "CARD":
                                        if (CARD.ToString() == "0" || String.IsNullOrEmpty(CARD) || dataItem.RowOperation == "U" || dataItem.RowOperation == "D")
                                        {
                                            CARD = PKFilters[1].ToString();
                                        }
                                        break;
                                    case "LLINE":
                                        if (CARD.ToString() == "0" || dataItem.RowOperation == "U" || dataItem.RowOperation == "D")
                                        {
                                            LLINE = PKFilters[1].ToString();
                                        }
                                        break;
                                }
                            }
                        }
                    }
                }

                //default CODE as FM - Filed Modile
                CODE = "FM";
                //Get CARD and LINE from CAMA -check all records including DEACTIVATED records
                if (!String.IsNullOrEmpty(CARD))
                {
                    if (Int32.Parse(CARD) > 0 && dataItem.RowOperation == "I" && (dataItem.TargetTable == "DWELDAT" || dataItem.TargetTable == "COMDAT"))
                    {
                        string CardCAMA = TTServiceCall(requestUpload.propertyID, "card", dataItem.TargetTable, "0", "0");
                        if (CardCAMA != "0" && (Int32.Parse(CARD) <= Int32.Parse(CardCAMA))) { CARD = (Int32.Parse(CardCAMA) + Int32.Parse(CARD)).ToString(); }
                    }
                    if (Int32.Parse(CARD) > 0 && dataItem.RowOperation == "I" && (dataItem.TargetTable == "ADDN" || dataItem.TargetTable == "COMINTEXT" || dataItem.TargetTable == "OBY"))
                    {
                        string LlineCAMA = TTServiceCall(requestUpload.propertyID, "line", dataItem.TargetTable, CARD, "0");
                        //if (LlineCAMA != "00" && (Int32.Parse(LLINE) <= Int32.Parse(LlineCAMA))) { LLINE = (Int32.Parse(LlineCAMA) +1).ToString(); }
                        if (LlineCAMA != "00" && ((Int32.Parse(LlineCAMA) - Int32.Parse(LLINE)) == 1)) { LLINE = (Int32.Parse(LlineCAMA) + 1).ToString(); }
                    }
                }
                // Force the DataValue=0, if int, smallint
                if (dataItem.TargetColumnType != null && dataItem.DataValue != null && dataItem.DataValue == "")
                {
                    switch (dataItem.TargetColumnType.ToLower())
                    {
                        case "int":
                        case "smallint":
                            newDataItemV2.DataValue = "0";
                            break;
                    }
                }
                else if (String.IsNullOrEmpty(dataItem.DataValue)) { dataItem.DataValue = "0"; }

               // if (dataItem.TargetColumn == "comntno") { COMMNO = dataItem.DataValue.ToString(); }
                string TGColumn = string.Empty;
                TGColumn = dataItem.TargetColumn.ToUpper();

                // if Target table is changed and not the first record
                // Or there are updates and inserts for the same Target table or multiples notes (eg. when is only on category sent to CAMA)
                if ((TGCTable != dataItem.TargetTable && !String.IsNullOrEmpty(TGCTable))
                    || (TGCTable == dataItem.TargetTable && (!String.IsNullOrEmpty(RowOperatioOld) && dataItem.RowOperation != RowOperatioOld))
                    || ((TGCTable == dataItem.TargetTable && (!String.IsNullOrEmpty(LLINEold) && LLINE != LLINEold))
                    || (TGCTable == dataItem.TargetTable && (!String.IsNullOrEmpty(CARDold) && CARD != CARDold)))
                    || (TGCTable == dataItem.TargetTable && (!String.IsNullOrEmpty(CARDold) && CARD != CARDold))
                    || (TGCTable == dataItem.TargetTable && (!String.IsNullOrEmpty(COMMNOold) && COMMNO != COMMNOold))
                    )
                {
                    writer.WriteEndElement();
                    if (TGCTable != dataItem.TargetTable && !String.IsNullOrEmpty(TGCTable))
                    {
                        writer.WriteEndElement();
                        writer.WriteStartElement(dataItem.TargetTable + "S");
                    }
                    writer.WriteStartElement(dataItem.TargetTable);
                    if (dataItem.TargetTable == "COMNT" && dataItem.RowOperation != "D")
                    { writer.WriteAttributeString("MODE", "I"); }
                    writer.WriteStartElement("JUR");
                    writer.WriteString(WebConfigurationManager.AppSettings["JUR"]);
                    writer.WriteEndElement();
                    writer.WriteStartElement("PARID");
                    writer.WriteString(requestUpload.propertyID);
                    writer.WriteEndElement();
                    if ((!String.IsNullOrEmpty(CARD) && CARD != "0") && dataItem.TargetTable != "PARDAT" && dataItem.RowOperation != "I")
                    {
                        writer.WriteStartElement("CARD");
                        writer.WriteString(CARD);
                        writer.WriteEndElement();
                    }
                    if (!String.IsNullOrEmpty(LLINE) && (dataItem.RowOperation == "U" || dataItem.RowOperation == "D") && dataItem.TargetTable != "DWELDAT" && dataItem.TargetTable != "PARDAT" && dataItem.TargetTable != "COMDAT")
                    {
                        writer.WriteStartElement("LLINE");
                        writer.WriteString(LLINE);
                        writer.WriteEndElement();
                    }
                    if (dataItem.TargetTable != "COMNT")
                    {
                        writer.WriteStartElement("TAXYR");
                        writer.WriteString(WebConfigurationManager.AppSettings["TAXYR"]);
                        writer.WriteEndElement();
                        if (dataItem.RowOperation == "D")
                            {
                            writer.WriteStartElement("DEACTIVAT");
                            writer.WriteString(DateTime.Now.ToString("dd-MMM-yyyy"));
                            writer.WriteEndElement();
                            }
                        else
                            {
                            writer.WriteStartElement("CUR");
                            writer.WriteString("Y"); 
                            writer.WriteEndElement();
                            }
                    }
                    else
                    {
                        //writer.WriteStartElement("WEN");
                        //writer.WriteString(DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss"));
                        //writer.WriteEndElement();
                        //writer.WriteStartElement("WHO");
                        //if (!String.IsNullOrEmpty(requestUpload.userExternalID)) { writer.WriteString(requestUpload.userExternalID.ToString()); }
                        //else { writer.WriteString(WebConfigurationManager.AppSettings["CAMAusername"].ToString());}
                        //writer.WriteEndElement();
                    }
                    //do not create card andlline element when Delete
                    if ((dataItem.TargetTable != "CARD" || dataItem.TargetTable != "LLINE" ) && dataItem.RowOperation == "D")
                    {
                        writer.WriteStartElement(TGColumn);
                        writer.WriteString(dataItem.DataValue);
                        writer.WriteEndElement();
                    }
                    else
                    if (dataItem.RowOperation != "D")
                    {
                        writer.WriteStartElement(TGColumn);
                        if (TGColumn == "LLINE") { writer.WriteString(LLINE); }
                        else if (TGColumn == "CODE") { writer.WriteString("FM"); }
                        else { writer.WriteString(dataItem.DataValue); }
                        writer.WriteEndElement();
                    }
                }
                    else if (String.IsNullOrEmpty(TGCTable))
                    {
                        writer.WriteStartElement(dataItem.TargetTable + "S");
                        writer.WriteStartElement(dataItem.TargetTable);
                    if (dataItem.TargetTable == "COMNT") { writer.WriteAttributeString("MODE", "I"); }
                        writer.WriteStartElement("JUR");
                        writer.WriteString(WebConfigurationManager.AppSettings["JUR"]);
                        writer.WriteEndElement();
                        writer.WriteStartElement("PARID");
                        writer.WriteString(requestUpload.propertyID);
                        writer.WriteEndElement();
                        if ((!String.IsNullOrEmpty(CARD) && CARD != "0") && dataItem.TargetTable != "PARDAT" && dataItem.RowOperation != "I")
                        {
                            writer.WriteStartElement("CARD");
                            writer.WriteString(CARD);
                            writer.WriteEndElement();
                        }
                        if (!String.IsNullOrEmpty(LLINE) && (dataItem.RowOperation == "U" || dataItem.RowOperation == "D") && dataItem.TargetTable != "DWELDAT" && dataItem.TargetTable != "PARDAT" && dataItem.TargetTable != "COMDAT")
                        {
                            writer.WriteStartElement("LLINE");
                            writer.WriteString(LLINE);
                            writer.WriteEndElement();
                        }
                    if (dataItem.TargetTable != "COMNT")
                    {
                        writer.WriteStartElement("TAXYR");
                        writer.WriteString(WebConfigurationManager.AppSettings["TAXYR"]);
                        writer.WriteEndElement();
                        // for deactivate add data for <DEACTIVAT> 
                        if (dataItem.RowOperation == "D")
                        {
                            writer.WriteStartElement("DEACTIVAT");
                            writer.WriteString(DateTime.Now.ToString("dd-MMM-yyyy"));
                            writer.WriteEndElement();
                        }
                        else
                        {
                            writer.WriteStartElement("CUR");
                            writer.WriteString("Y");
                            writer.WriteEndElement();
                        }
                        //if (dataItem.RowOperation == "U" && !String.IsNullOrEmpty(IASW_ID))
                        //{
                        //    writer.WriteStartElement("IASW_ID");
                        //    writer.WriteString(IASW_ID);
                        //    writer.WriteEndElement();
                        //}
                    }
                    else
                    {
                        //writer.WriteStartElement("WEN");
                        //writer.WriteString(DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss"));
                        //writer.WriteEndElement();
                        //if (!String.IsNullOrEmpty(requestUpload.userExternalID)) { writer.WriteString(requestUpload.userExternalID.ToString()); }
                        //else { writer.WriteString(WebConfigurationManager.AppSettings["CAMAusername"].ToString()); }
                        //writer.WriteEndElement();
                    }
                        //do not create card andlline element whe Delete
                        //if ((TGColumn != "CARD" || TGColumn != "LLINE") && dataItem.RowOperation == "D")
                        //    {
                        //    writer.WriteStartElement(TGColumn);
                        //    writer.WriteString(dataItem.DataValue);
                        //    writer.WriteEndElement();
                        //}
                       // else 
                        if(dataItem.RowOperation != "D")
                        {
                            writer.WriteStartElement(TGColumn);
                            if (TGColumn == "LLINE") { writer.WriteString(LLINE); }
                            else if (TGColumn == "CODE") { writer.WriteString("FM"); }
                            else { writer.WriteString(dataItem.DataValue); }
                            //writer.WriteString(dataItem.DataValue);
                            writer.WriteEndElement();
                        }
                }
                    else if (TGCTable == dataItem.TargetTable)
                    {
                        //if this is a category based on lline (eg.ADDN)
                        if (LLINEold != LLINE && !String.IsNullOrEmpty(LLINE)) 
                        {
                        writer.WriteEndElement();
                        writer.WriteStartElement(dataItem.TargetTable);
                        writer.WriteStartElement("JUR");
                        writer.WriteString(WebConfigurationManager.AppSettings["JUR"]);
                        writer.WriteEndElement();
                        writer.WriteStartElement("PARID");
                        writer.WriteString(requestUpload.propertyID);
                        writer.WriteEndElement();
                        writer.WriteStartElement("TAXYR");
                        writer.WriteString(WebConfigurationManager.AppSettings["TAXYR"]);
                        writer.WriteEndElement();
                        if (dataItem.RowOperation == "D")
                        {
                            writer.WriteStartElement("DEACTIVAT");
                            writer.WriteString(DateTime.Now.ToString("dd-MMM-yyyy"));
                            writer.WriteEndElement();
                        }
                        else
                        {
                            writer.WriteStartElement("CUR");
                            writer.WriteString("Y");
                            writer.WriteEndElement();
                        }
                        writer.WriteStartElement("CARD");
                        writer.WriteString(CARD);
                        writer.WriteEndElement();
                        writer.WriteStartElement("LLINE");
                        writer.WriteString(LLINE);
                        writer.WriteEndElement();
                        //writer.WriteStartElement(TGColumn);
                        //writer.WriteString(dataItem.DataValue);
                        //writer.WriteEndElement();

                    }
                        //if ((dataItem.TargetTable != "CARD" || dataItem.TargetTable != "LLINE") && dataItem.RowOperation != "D")
                        //{
                        //    writer.WriteStartElement(TGColumn);
                        //    writer.WriteString(dataItem.DataValue);
                        //    writer.WriteEndElement();
                        //}
                        //else 
                        if (dataItem.RowOperation != "D")
                        {
                            writer.WriteStartElement(TGColumn);
                            if (TGColumn == "LLINE") { writer.WriteString(LLINE); }
                            else if (TGColumn == "CODE") { writer.WriteString("FM"); }
                            else { writer.WriteString(dataItem.DataValue); }
                            //writer.WriteString(dataItem.DataValue);
                            writer.WriteEndElement();
                        }
                }
                    else
                    {
                        //writer.WriteStartElement(TGColumn);
                        ////writer.WriteStartElement(dataItem.TargetColumn);
                        //writer.WriteString(dataItem.DataValue);
                        //writer.WriteEndElement();

                    }
                CAIDold = CAID.ToString();
                LLINEold = LLINE.ToString();
                CARDold = CARD.ToString();
                RowOperatioOld = dataItem.RowOperation.ToString();
                COMMNOold = COMMNO.ToString();  
                //Save the Target Table name for switching the XML element

                TGCTable = dataItem.TargetTable;

                newDataItemV2.insertedID = null;
                newDataItemV2.statusID = 0;
                newDataItemV2.hashCode = "";
                newDataItemV2.TargetTable = dataItem.TargetTable;
                newDataItemV2.TargetColumn = dataItem.TargetColumn;
                newDataItemV2.TargetColumnType = dataItem.TargetColumnType;
                newDataItemV2.DataValue = dataItem.DataValue;
                newDataItemV2.DataValue_old = dataItem.DataValue_old;
                newDataItemV2.TargetFilter = dataItem.TargetFilter;
                newDataItemV2.RowPKFilter = dataItem.RowPKFilter;
                newDataItemV2.RowOperation = dataItem.RowOperation;
                newDataItemV2.ItemOperation = dataItem.ItemOperation;
                newDataItemV2.UpdateType = dataItem.UpdateType;
                newDataItemV2.ModifiedBy = dataItem.ModifiedBy;
                newDataItemV2.ModifiedDate = dataItem.ModifiedDate;

                // Force the DataValue=0, if int, smallint
                if (dataItem.TargetColumnType != null && dataItem.DataValue != null && dataItem.DataValue == "")
                {
                    switch (dataItem.TargetColumnType.ToLower())
                    {
                        case "int":
                        case "smallint":
                            newDataItemV2.DataValue = "0";
                            break;
                    }
                }

                newDataItemV2.hashCode = newDataItemV2.Get8CharacterMD5Hash();

                dataItemsV2.Add(newDataItemV2);
            }
          
            //add sketch data to XML node before closing the XML file
            //writer.WriteEndElement();
            //writer.WriteEndElement();
            //writer.WriteEndDocument();

            //xmlString = sw.ToString();
            //writer.Close();

            // Add media items
            List<UploadMediaV2> mediaItemsV2 = new List<UploadMediaV2>();
            foreach (UploadMediaV2 mediaItem in requestUpload.media)
            {
                
                UploadMediaV2 newMediaItemV2 = new UploadMediaV2();

                //add sketch data to XML node 
                if (mediaItem.IsSketch == "1" && mediaItem.DescType == "4")
                {
                    string iasw_id = TTServiceCall(requestUpload.propertyID, "iasw_id", mediaItem.TargetTable, "0", "0");
                    rtnRequestUploadV2.hasSkecth = "1";

                    writer.WriteStartElement("APEXSKETCHS");
                    writer.WriteStartElement("APEXSKETCH");
                    //writer.WriteAttributeString("id", "2");
                    writer.WriteStartElement("CUR");
                    writer.WriteString("Y");
                    writer.WriteEndElement();
                    writer.WriteStartElement("JUR");
                    writer.WriteString(WebConfigurationManager.AppSettings["JUR"]);
                    writer.WriteEndElement();
                    writer.WriteStartElement("TAXYR");
                    writer.WriteString(WebConfigurationManager.AppSettings["TAXYR"]);
                    writer.WriteEndElement();
                    writer.WriteStartElement("PARID");
                    writer.WriteString(requestUpload.propertyID);
                    writer.WriteEndElement();
                    writer.WriteStartElement("IASW_ID");
                    writer.WriteString(iasw_id);
                    writer.WriteEndElement();
                    writer.WriteStartElement("SKETCHFILE");
                    writer.WriteString(ResizeImageBase64String(mediaItem.ImageData));
                    writer.WriteEndElement();

                }

                newMediaItemV2.insertedID = null;
                newMediaItemV2.statusID = 0;
                newMediaItemV2.hashCode = "";
                newMediaItemV2.TargetTable = mediaItem.TargetTable;
                newMediaItemV2.TargetColumn = mediaItem.TargetColumn;
                newMediaItemV2.TargetColumnType = mediaItem.TargetColumnType;
                newMediaItemV2.DataValue = mediaItem.DataValue;
                newMediaItemV2.DataValue_old = mediaItem.DataValue_old;
                newMediaItemV2.TargetFilter = mediaItem.TargetFilter;
                newMediaItemV2.RowPKFilter = mediaItem.RowPKFilter;
                newMediaItemV2.RowOperation = mediaItem.RowOperation;
                newMediaItemV2.ItemOperation = mediaItem.ItemOperation;
                newMediaItemV2.UpdateType = mediaItem.UpdateType;
                newMediaItemV2.ModifiedBy = mediaItem.ModifiedBy;
                newMediaItemV2.ModifiedDate = mediaItem.ModifiedDate;

                newMediaItemV2.DescType = mediaItem.DescType;
                newMediaItemV2.DescString = mediaItem.DescString;
                newMediaItemV2.DescNote = mediaItem.DescNote;
                newMediaItemV2.ImageData = mediaItem.ImageData;
                newMediaItemV2.IsSketch = mediaItem.IsSketch;
                newMediaItemV2.Url= mediaItem.Url;

                newMediaItemV2.hashCode = newMediaItemV2.Get8CharacterMD5Hash();

                // For image, resize the image
                if (newMediaItemV2.DescType == "1" && newMediaItemV2.ImageData != null)
                   // if (newMediaItemV2.IsSketch == "0" && newMediaItemV2.ImageData != null)
                    {
                    newMediaItemV2.ImageData = ResizeImageBase64String(newMediaItemV2.ImageData);
                }

                mediaItemsV2.Add(newMediaItemV2);
            }
            rtnRequestUploadV2.data = dataItemsV2.ToArray();
            rtnRequestUploadV2.media = mediaItemsV2.ToArray();



            // Compute hash
            rtnRequestUploadV2.hashCode = rtnRequestUploadV2.Get8CharacterMD5Hash();

            // Close XML 
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteEndDocument();

            xmlString = sw.ToString();
            writer.Close();

            return rtnRequestUploadV2;
            //   return (XmlTextWriter)writer;
        }

        private string ResizeImageBase64String(string imageDataBase64String)
        {
            string imageString = imageDataBase64String;
            string imageType = string.Empty;
            byte[] imageBlob = new byte[1];
            GetBlobAndType(imageString, ref imageBlob, ref imageType);

            if (imageType != "application/ax7")
            {
                imageBlob = Resize2_640x480(imageBlob);
            }
            //imageBlob = Resize2_640x480(imageBlob);

            //only if converting from png
            if (imageType == "image/png")
            {
                imageBlob = ConvertPngToJpg(imageBlob); // Convert to jpg as customCAMA only accepts jpg
            }

            //imageString = "data:image/jpeg;base64," + System.Convert.ToBase64String(imageBlob);
            imageString = System.Convert.ToBase64String(imageBlob);
            return imageString;
        }
        private byte[] ResizeImageBase64String2(string imageDataBase64String)
        {
            string imageString = imageDataBase64String;
            string imageType = string.Empty;
            byte[] imageBlob = new byte[1];
            GetBlobAndType(imageString, ref imageBlob, ref imageType);



            if (imageType == "image/png")
            {
                imageBlob = ConvertPngToJpg(imageBlob); // Convert to jpg as customCAMA only accepts jpg
            }

            //imageString = "data:image/jpeg;base64," + System.Convert.ToBase64String(imageBlob);
           // imageString = System.Convert.ToBase64String(imageBlob);
            return imageBlob;
        }
        private string GetBlobAndType(string base64String, ref byte[] blob, ref string imageType)
        {
            imageType = "";

            string[] splitStr = base64String.Split(';');
            foreach (string i in splitStr)
            {
                if (i.IndexOf("data:") >= 0)
                {
                    imageType = i.Substring(i.IndexOf("data:") + 5, (i.Length - i.IndexOf("data:") - 5));
                }
                if (i.IndexOf("base64,") >= 0)
                {
                    string blobStr = i.Substring(i.IndexOf("base64,") + 7, (i.Length - i.IndexOf("base64,") - 7));
                    blob = System.Convert.FromBase64String(blobStr);
                }
            }

            return imageType;
        }


        public static byte[] Resize2_640x480(byte[] byteImageIn)
        {
            byte[] currentByteImageArray = byteImageIn;
            double scale = 1f;

            MemoryStream inputMemoryStream = new MemoryStream(byteImageIn);
            System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(inputMemoryStream);

            if (fullsizeImage.Width > 640)
            {
                scale = 640.0f / fullsizeImage.Width;
                if (480.0f / fullsizeImage.Height < scale)
                    scale = 480.0f / fullsizeImage.Height;

                Bitmap fullSizeBitmap = new Bitmap(fullsizeImage, new Size((int)(fullsizeImage.Width * scale), (int)(fullsizeImage.Height * scale)));
                MemoryStream resultStream = new MemoryStream();

                fullSizeBitmap.Save(resultStream, fullsizeImage.RawFormat);

                currentByteImageArray = resultStream.ToArray();
                resultStream.Dispose();
                resultStream.Close();
            }

            return currentByteImageArray;
        }
        private static byte[] ConvertPngToJpg(byte[] pngByteArray)
        {
            byte[] returnValue = null;
            using (var inStream = new MemoryStream(pngByteArray))
            {
                using (var outStream = new MemoryStream())
                {
                    var imageStream = System.Drawing.Image.FromStream(inStream);
                    Bitmap bmp = new Bitmap(imageStream.Width, imageStream.Height);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.DrawImageUnscaled(imageStream, 0, 0);
                    }

                    bmp.Save(outStream, ImageFormat.Jpeg);
                    returnValue = outStream.ToArray();
                }
            }

            return returnValue;
        }

        private static byte[] AddWaterMark(byte[] byteImageIn, string watermarkText)
        {
            byte[] currentByteImageArray = byteImageIn;
            MemoryStream ms = new MemoryStream(byteImageIn);

            System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
            Graphics gr = Graphics.FromImage(img);

            gr.FillRectangle(Brushes.Black, 0, 0, img.Width, 20);
            gr.DrawString(watermarkText, new Font("Arial", 12f), Brushes.White, 2, 2);

            MemoryStream outputStream = new MemoryStream();
            img.Save(outputStream, ImageFormat.Jpeg);

            currentByteImageArray = outputStream.ToArray();
            outputStream.Dispose();
            outputStream.Close();

            return currentByteImageArray;
        }


        private void LogUploadUpdatesV2(ilaUploadV2 requestUploadV2, string requestBody)
        {
            if (requestBody == null)
                return;
            try
            {
                string ConnectionString = WebConfigurationManager.ConnectionStrings["dbCAMA"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // to ilaCAMAUpdates
                    using (SqlCommand command = new SqlCommand("dbo.sp_ilaInsertCAMAUpdatesV2", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandTimeout = 300;

                        command.Parameters.Add(new SqlParameter("@propertyID", requestUploadV2.propertyID));
                        command.Parameters.Add(new SqlParameter("@userName", requestUploadV2.userName));
                        command.Parameters.Add(new SqlParameter("@uploadedJSON", requestBody.ToString()));
                        command.Parameters.Add(new SqlParameter("@hashCode", requestUploadV2.hashCode));
                        command.Parameters.Add(new SqlParameter("@cama", WebConfigurationManager.AppSettings["Enviroment"]));

                        SqlParameter pvNewId = new SqlParameter();
                        pvNewId.ParameterName = "@id";
                        pvNewId.DbType = DbType.Int32;
                        pvNewId.Direction = ParameterDirection.Output;
                        command.Parameters.Add(pvNewId);

                        SqlParameter pvNewStatusId = new SqlParameter();
                        pvNewStatusId.ParameterName = "@statusID";
                        pvNewStatusId.DbType = DbType.Int32;
                        pvNewStatusId.Direction = ParameterDirection.Output;
                        command.Parameters.Add(pvNewStatusId);

                        command.ExecuteNonQuery();
                        requestUploadV2.insertedID = (int?)command.Parameters["@id"].Value;
                        requestUploadV2.statusID = (int)command.Parameters["@statusID"].Value;
                    }

                    // to ilaCAMADataUpdates
                    foreach (UploadDatumV2 dataItem in requestUploadV2.data)
                    {
                        using (SqlCommand command = new SqlCommand("dbo.sp_ilaInsertCAMADataUpdatesV2", connection))
                        {
                            command.CommandType = System.Data.CommandType.StoredProcedure;
                            command.CommandTimeout = 300;

                            command.Parameters.Add(new SqlParameter("@propertyID", requestUploadV2.propertyID));
                            command.Parameters.Add(new SqlParameter("@modifiedBy", dataItem.ModifiedBy));
                            command.Parameters.Add(new SqlParameter("@modifiedDate", dataItem.ModifiedDate));
                            command.Parameters.Add(new SqlParameter("@TargetTable", dataItem.TargetTable));
                            command.Parameters.Add(new SqlParameter("@TargetColumn", dataItem.TargetColumn));
                            command.Parameters.Add(new SqlParameter("@TargetColumnType", dataItem.TargetColumnType));
                            command.Parameters.Add(new SqlParameter("@DataValue", dataItem.DataValue));
                            command.Parameters.Add(new SqlParameter("@DataValue_old", dataItem.DataValue_old));
                            command.Parameters.Add(new SqlParameter("@TargetFilter", dataItem.TargetFilter));
                            command.Parameters.Add(new SqlParameter("@RowPKFilter", dataItem.RowPKFilter));
                            command.Parameters.Add(new SqlParameter("@RowOperation", dataItem.RowOperation));
                            command.Parameters.Add(new SqlParameter("@ItemOperation", dataItem.ItemOperation));
                            command.Parameters.Add(new SqlParameter("@UpdateType", dataItem.UpdateType));
                            command.Parameters.Add(new SqlParameter("@hashCode", dataItem.hashCode));
                            command.Parameters.Add(new SqlParameter("@cama", WebConfigurationManager.AppSettings["Enviroment"])); 

                            SqlParameter pvNewId = new SqlParameter();
                            pvNewId.ParameterName = "@id";
                            pvNewId.DbType = DbType.Int32;
                            pvNewId.Direction = ParameterDirection.Output;
                            command.Parameters.Add(pvNewId);

                            SqlParameter pvNewStatusId = new SqlParameter();
                            pvNewStatusId.ParameterName = "@statusID";
                            pvNewStatusId.DbType = DbType.Int32;
                            pvNewStatusId.Direction = ParameterDirection.Output;
                            command.Parameters.Add(pvNewStatusId);

                            command.ExecuteNonQuery();
                            dataItem.insertedID = (int?)command.Parameters["@id"].Value;
                            dataItem.statusID = (int)command.Parameters["@statusID"].Value;
                            
                        }
                    }
                   
                    // to ilaCAMAMediaUpdates
                    foreach (UploadMediaV2 mediaItem in requestUploadV2.media)
                    {
                        using (SqlCommand command = new SqlCommand("dbo.sp_ilaInsertCAMAMediaUpdatesV2", connection))
                        {
                            command.CommandType = System.Data.CommandType.StoredProcedure;
                            command.CommandTimeout = 300;

                            command.Parameters.Add(new SqlParameter("@propertyID", requestUploadV2.propertyID));
                            command.Parameters.Add(new SqlParameter("@modifiedBy", mediaItem.ModifiedBy));
                            command.Parameters.Add(new SqlParameter("@modifiedDate", mediaItem.ModifiedDate));
                            command.Parameters.Add(new SqlParameter("@TargetTable", mediaItem.TargetTable));
                            command.Parameters.Add(new SqlParameter("@TargetColumn", mediaItem.TargetColumn));
                            command.Parameters.Add(new SqlParameter("@TargetColumnType", mediaItem.TargetColumnType));
                            command.Parameters.Add(new SqlParameter("@DataValue", mediaItem.DataValue));
                            command.Parameters.Add(new SqlParameter("@DataValue_old", mediaItem.DataValue_old));
                            command.Parameters.Add(new SqlParameter("@TargetFilter", mediaItem.TargetFilter));
                            command.Parameters.Add(new SqlParameter("@RowPKFilter", mediaItem.RowPKFilter));
                            command.Parameters.Add(new SqlParameter("@RowOperation", mediaItem.RowOperation));
                            command.Parameters.Add(new SqlParameter("@ItemOperation", mediaItem.ItemOperation));
                            command.Parameters.Add(new SqlParameter("@UpdateType", mediaItem.UpdateType));
                            command.Parameters.Add(new SqlParameter("@DescType", mediaItem.DescType));
                            command.Parameters.Add(new SqlParameter("@DescString", mediaItem.DescString));
                            command.Parameters.Add(new SqlParameter("@DescNote", mediaItem.DescNote));
                            command.Parameters.Add(new SqlParameter("@ImageData", mediaItem.ImageData));
                            command.Parameters.Add(new SqlParameter("@IsSketch", mediaItem.IsSketch));
                            command.Parameters.Add(new SqlParameter("@hashCode", mediaItem.hashCode));
                            command.Parameters.Add(new SqlParameter("@cama", WebConfigurationManager.AppSettings["Enviroment"]));

                            SqlParameter pvNewId = new SqlParameter();
                            pvNewId.ParameterName = "@id";
                            pvNewId.DbType = DbType.Int32;
                            pvNewId.Direction = ParameterDirection.Output;
                            command.Parameters.Add(pvNewId);

                            SqlParameter pvNewStatusId = new SqlParameter();
                            pvNewStatusId.ParameterName = "@statusID";
                            pvNewStatusId.DbType = DbType.Int32;
                            pvNewStatusId.Direction = ParameterDirection.Output;
                            command.Parameters.Add(pvNewStatusId);

                            command.ExecuteNonQuery();
                            mediaItem.insertedID = (int?)command.Parameters["@id"].Value;
                            mediaItem.statusID = (int)command.Parameters["@statusID"].Value;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void CheckAndRemoveDuplicatedItems(ilaUploadV2 requestUploadV2)
        {

            // Transfer non-finished data items
            List<UploadDatumV2> dataItemsV2 = new List<UploadDatumV2>();
            foreach (UploadDatumV2 dataItem in requestUploadV2.data)
            {
                if (dataItem.statusID != 100)
                {
                    dataItemsV2.Add(dataItem);
                }
            }

            // Transfer non-finished media items
            List<UploadMediaV2> mediaItemsV2 = new List<UploadMediaV2>();
            foreach (UploadMediaV2 mediaItem in requestUploadV2.media)
            {
                if (mediaItem.statusID != 100)
                {
                    mediaItemsV2.Add(mediaItem);
                }
            }

            requestUploadV2.data = dataItemsV2.ToArray();
            requestUploadV2.media = mediaItemsV2.ToArray();
        }

        private string GetDocumentContents(HttpRequest Request)
        {
            string documentContents;
            using (Stream receiveStream = Request.InputStream)
            {
                using (StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8))
                {
                    documentContents = readStream.ReadToEnd();
                }
            }
            return documentContents;
        }

        private string TTServiceCall(string PropID, string NumberType, string BuildType, string CardNumber, string LastCard)
        {
            string CurrentNumer = "00"; // stores line number which can be "0"
            string CurrentNumerD = "0";
            string CurrentNumerC = "0";
 

            TTService.TransactionClient transactionClient = new TTService.TransactionClient();
            transactionClient.ChannelFactory.Endpoint.Behaviors.Remove<System.ServiceModel.Description.ClientCredentials>();
            transactionClient.ChannelFactory.Endpoint.Behaviors.Add(new CustomCredentials());
            transactionClient.ClientCredentials.UserName.UserName = WebConfigurationManager.AppSettings["CAMAusername"];
            transactionClient.ClientCredentials.UserName.Password = WebConfigurationManager.AppSettings["CAMAPassword"];

            TransactionGetRequest req = new TransactionGetRequest();
            req.TaxYear = int.Parse(WebConfigurationManager.AppSettings["TAXYR"]);
            req.Jurisdiction = WebConfigurationManager.AppSettings["JUR"];
            req.TransactionName = WebConfigurationManager.AppSettings["TRANS_NAME"];
            req.IncludeDeactivatedRecords = true;
            req.IncludeHistoryRecords = false;

            req.SubjectId = PropID.ToString();

            string returnXml;
            string xmlText = string.Empty;
            try
            {
                returnXml = transactionClient.GetTransactionXml(req);

                //return number of current cards - NOT DEACTIVATED
                //int pFrom = returnXml.IndexOf("<OFCARD>") + "<OFCARD>".Length;
                //int pTo = returnXml.LastIndexOf("</OFCARD>");
                //String CurCards = returnXml.Substring(pFrom, pTo - pFrom);

                byte[] encodedString = Encoding.UTF8.GetBytes(returnXml);
                MemoryStream ms = new MemoryStream(encodedString);
                ms.Flush();
                ms.Position = 0;

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(ms);
                //return number of current cards - NOT DEACTIVATED
                int cFrom = returnXml.IndexOf("<OFCARD>") + "<OFCARD>".Length;
                int cTo = returnXml.IndexOf("</OFCARD>");
                String CurCards = returnXml.Substring(cFrom, cTo - cFrom);

                if (NumberType == "line")
                {
                    XmlNodeList xnList = xmlDoc.SelectNodes("//PRC/PROPERTY/" + BuildType.ToString() + "S/" + BuildType.ToString());
                    if (xnList != null)
                    {
                        foreach (XmlNode xn in xnList)
                        {
                            string card = xn["CARD"].InnerText;
                            if (card == CardNumber.ToString())
                            {
                                string lline = xn["LLINE"].InnerText;
                                CurrentNumer = lline;
                            }
                        }
                        return CurrentNumer;
                    }
                    else { return CurrentNumer; }
                }
                else if (NumberType == "card")
                {
                    XmlNodeList xnListD = xmlDoc.SelectNodes("//PRC/PROPERTY/DWELDATS/DWELDAT");
                    if (xnListD != null)
                    {
                        foreach (XmlNode xn in xnListD)
                        {
                            string card = xn["CARD"].InnerText;
                            CurrentNumerD = card;
                        }
                    }

                    XmlNodeList xnListC = xmlDoc.SelectNodes("//PRC/PROPERTY/COMDATS/COMDAT");
                    if (xnListC != null)
                    {
                        foreach (XmlNode xn in xnListC)
                        {
                            string card = xn["CARD"].InnerText;
                            CurrentNumerC = card;
                        }
                    }
                    if (Int32.Parse(CurrentNumerD) > Int32.Parse(CurrentNumerC))
                        {
                        if (LastCard == "0")
                        { return (Int32.Parse(CurrentNumerD) - Int32.Parse(CurCards)).ToString(); }
                        else { return CurrentNumerD; }
                        }
                    else 
                        {
                        if (LastCard == "0")
                        { return (Int32.Parse(CurrentNumerC) - Int32.Parse(CurCards)).ToString(); }
                        else { return CurrentNumerC; }
                    }
                }
                // get IASW_ID for sketch update
                else if (NumberType == "iasw_id")
                {
                    XmlNodeList xnListAP = xmlDoc.SelectNodes("//PRC/PROPERTY/APEXSKETCHS/APEXSKETCH");
                    if (xnListAP != null)
                    { 
                        foreach (XmlNode xn in xnListAP)
                        {
                            string IASW_ID = xn["IASW_ID"].InnerText;
                            CurrentNumer = IASW_ID;
                        }
                        return CurrentNumer;
                    }
                    else { return CurrentNumer; }
                }
                // get TRANS_ID . if not 0 the recoed is locked
                else if (NumberType == "trans_id")
                {
                    XmlNodeList xnListTR = xmlDoc.SelectNodes("//PRC/INFO");
                    if (xnListTR != null)
                    {
                        foreach (XmlNode xn in xnListTR)
                        {
                            string TRANS_ID = xn["TRANS_ID"].InnerText;
                            CurrentNumer = TRANS_ID;
                        }
                        return CurrentNumer;
                    }
                    else { return CurrentNumer; }
                }
                else { return CurrentNumer; }
            }
            catch (Exception ex)
            {
                return CurrentNumer;
            }

        }

        private void UpdateCAMAUploadV2Status(int? transID, SqlConnection connection)
        {
            // Update the CAMA Data status
            using (SqlCommand command = new SqlCommand("sp_ilaUpdateCAMAStatusV2", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.CommandTimeout = 300;
                command.Parameters.Clear();
               

                // Mark each item to "status 100"
                command.Parameters.Add(new SqlParameter("@ID", transID));

                int spresults = command.ExecuteNonQuery();
            }
        }

        private void UpdateMediaCAMAUploadV2Status(int? transID, SqlConnection connection)
        {
            // Update the CAMA Data status
            using (SqlCommand command = new SqlCommand("sp_ilaUpdateCAMAMediaStatusV2", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.CommandTimeout = 300;
                command.Parameters.Clear();


                // Mark each item to "status 100"
                command.Parameters.Add(new SqlParameter("@ID", transID));

                int spresults = command.ExecuteNonQuery();
            }
        }

        private void InsertAllTablesV2_UpdateType(string propertyID, string userName, string updateType)
        {
            try
            {
                string ConnectionString = WebConfigurationManager.ConnectionStrings["dbCAMA"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    // Upload the dates
                    using (SqlCommand command = new SqlCommand("ila.sp_ila_AllTablesInsertV2_UpdateType", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.CommandTimeout = 300;

                        command.Parameters.Add(new SqlParameter("@parcelID", propertyID));
                        command.Parameters.Add(new SqlParameter("@modifiedBy", userName));
                        command.Parameters.Add(new SqlParameter("@updateType", updateType));

                        int spresults = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private string retrieveToken()
        {
            string ftoken;
            // WebConfigurationManager.AppSettings["RestRequest"];
            //var client = new RestClient("https://opaoweb-01.assessororleans.gov/");
            var client = new RestClient(WebConfigurationManager.AppSettings["RestClient"]);
           // var request = new RestRequest("/iaswork/api/authenticate", Method.Put);
            var request = new RestRequest(WebConfigurationManager.AppSettings["RestRequest"], Method.Put);
            request.RequestFormat = DataFormat.Json;

            request.AddParameter("Username", WebConfigurationManager.AppSettings["CAMAusername"]);
            request.AddParameter("Password", WebConfigurationManager.AppSettings["CAMAPassword"]);
            request.AddParameter("RoleID", "1");
            var response = client.Execute(request);

            //if (response.StatusCode == HttpStatusCode.OK)
            //{
            string rawresponse = response.Content;

            Loadtoken loadtoken = JsonConvert.DeserializeObject<Loadtoken>(rawresponse);
            ftoken = loadtoken.token.ToString();
            // lblResponse.Text = loadtoken.token.ToString();
            //}

            //public async Task Main(string[] args)
            //{
            return loadtoken.token.ToString();
        }

        public async void LoadImage(ilaUploadV2 requestUploadV2)
        {
            //int checkLoadImage;
            using (HttpClient clientM = new HttpClient())
            {
                string ImageToken = string.Empty;
                for (int i = 0; i < requestUploadV2.media.Length; i++)
                {
                    //if (requestUploadV2.media[i].DescType == "1")
                    if (requestUploadV2.media[i].IsSketch == "0" && requestUploadV2.media[i].statusID != 100)
                        {

                        // Build image file name
                        string Filename;
                        Filename = string.Concat("Media_" + requestUploadV2.propertyID.ToString() + "_" + requestUploadV2.media[i].DataValue.ToString() + ".jpg");

                        // Build Card number: for Building image use Bnum from RowPKFilter; for parcel image use CARD=1
                        string Card;
                        if (requestUploadV2.media[i].TargetColumn == "Bnum")
                        {
                            if (requestUploadV2.media[i].RowOperation == "I")
                            { Card = TTServiceCall(requestUploadV2.propertyID, "card", requestUploadV2.media[i].TargetTable, "0","1"); }
                            else
                            {
                                List<String> cardnum;
                                cardnum = requestUploadV2.media[i].RowPKFilter.Split(new string[] { "~" }, StringSplitOptions.None)[1].Split(new string[] { "=" }, StringSplitOptions.None).ToList();
                                Card = cardnum[1];
                            }
                        }
                        else
                        { Card = "1"; }

                        // Build Category                      
                        string Category = string.Empty;
                        List<String> categories;
                        categories = requestUploadV2.media[i].DescNote.Split(new string[] { "~" }, StringSplitOptions.None).ToList();
              
                        if (categories.Count == 1)
                            { Category = categories[0]; }
                        else
                            { Category = categories[1]; }
                        //if (categories.IndexOf("PRIMARY") != -1)
                        //    { Category = "Primary View"; }
                        //    else
                        //    {
                        //    if (categories.IndexOf("SECONDARY") != -1)
                        //        { Category = "Secondary View"; }
                        //        else 
                        //        {
                        //        if (categories.IndexOf("FRONT VIEW") != -1)
                        //            { Category = "Front"; }
                        //        }

                        //    }

                        // Get the image data
                        byte[] bytes = System.Convert.FromBase64String(requestUploadV2.media[i].ImageData);
                    // Create the MIME content
                    MultipartFormDataContent content = new MultipartFormDataContent("-------------------------acebdf13572468");

                    Document JsonToupload = new Document();
                    JsonToupload.Id = null;
                    JsonToupload.Filename = Filename;
                    JsonToupload.Size = -1;
                    JsonToupload.CreatedOn = requestUploadV2.media[i].ModifiedDate;
                    JsonToupload.CreatedBy = WebConfigurationManager.AppSettings["ImageUsername"];
                    JsonToupload.Rank = 1;

                    JsonToupload.Fields.Add("Parid", requestUploadV2.propertyID);
                    JsonToupload.Fields.Add("Jur", WebConfigurationManager.AppSettings["JUR"]);
                    JsonToupload.Fields.Add("Photo Category", Category.ToString());
                    //JsonToupload.Fields.Add("Photo Category",  categories[1].ToString());
                    JsonToupload.Fields.Add("AttachmentTitle", Filename);
                    JsonToupload.Fields.Add("Notes", null);
                    JsonToupload.Fields.Add("AttachmentDescription", null);
                    JsonToupload.Fields.Add("Taxyr", WebConfigurationManager.AppSettings["TAXYR"]);
                    JsonToupload.Fields.Add("Card", Card.ToString());
                    JsonToupload.Fields.Add("Captured By", WebConfigurationManager.AppSettings["ImageUsername"]);
                    JsonToupload.Fields.Add("Photo Capture Date", requestUploadV2.media[i].ModifiedDate);
                    JsonToupload.Fields.Add("ModifiedBy", WebConfigurationManager.AppSettings["ImageUsername"]);
                    JsonToupload.Fields.Add("modificationDate", requestUploadV2.media[i].ModifiedDate);
                    JsonToupload.Fields.Add("ScanPages", "1");
                    JsonToupload.Fields.Add("ScanModificationDate", DateTime.Now.ToString());
                    JsonToupload.Fields.Add("Photo Load Date", DateTime.Now.ToString());

                    JsonToupload.EdmsDownloadUrl = "";
                    JsonToupload.DocumentTypeName = "Parcel Photo";

                    string jsonData = JsonConvert.SerializeObject(JsonToupload, Newtonsoft.Json.Formatting.Indented);

                    // Set the Content-Disposition header for the "form" parameter
                    var formContent = new StringContent(jsonData);

                    formContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "form"
                    };
                    formContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                    // Add the form parameter to the content
                    content.Add(formContent);

                    // Set the Content-Disposition header for the "file" parameter
                    var fileContent = new ByteArrayContent(bytes);
                    fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "file",
                        FileName = Filename
                    };
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                    // Add the file parameter to the content
                    content.Add(fileContent);

                     // Send the request
                    if (String.IsNullOrEmpty(ImageToken))
                        { ImageToken = retrieveToken().ToString();  }
                        // string _endPointURL = "https://opaoweb-01.assessororleans.gov/iaswork/api/document/file?token=" + ImageToken;
                        string _endPointURL = WebConfigurationManager.AppSettings["LoadImgEndPoint"] + ImageToken; 
                        Uri _endpoint = new Uri(_endPointURL);
                    HttpResponseMessage response = await clientM.PostAsync(_endPointURL, content);

                        // Update the CAMA JSON status when there are only images no data
                        string ConnectionString2 = WebConfigurationManager.ConnectionStrings["dbCAMA"].ConnectionString;
                        using (SqlConnection connection = new SqlConnection(ConnectionString2))
                        {
                            connection.Open();
                            UpdateMediaCAMAUploadV2Status(requestUploadV2.media[i].insertedID, connection);
                        }
                        // Handle the response
                        //    string responseContent = await responseM.Content.ReadAsStringAsync();
                        //  Console.WriteLine(responseContent);
                        //  HttpResponseMessage httpResponse = response.Result;
                        checkLoadImage = 1;
                }
                else
                { checkLoadImage = 0; }
            }
                return ;
            }
        }

        [AcceptVerbs("OPTIONS")]
        public HttpResponseMessage Options()
        {
            var resp = new HttpResponseMessage(HttpStatusCode.OK);
            resp.Headers.Add("Access-Control-Allow-Methods", "GET,POST,PUT,OPTIONS");

            return resp;
        }
    }
}
