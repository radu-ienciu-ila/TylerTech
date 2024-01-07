using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using static TylerTech.Models.DBModels;

namespace TylerTech.Models
{
    public class DBFunctions
    {

        public static AccountDetails getAccountDetails(int accountId, int appId)
        {
            AccountDetails details = new AccountDetails();
            details.isAdmin = false;
            

           //// using (SqlConnection conn = new SqlConnection(getConnectionStr("ilaAccountsV2")))
           // {
           //     conn.Open();
           //     using (SqlCommand cmd = new SqlCommand("pr_Acct_getAccountWithDetails", conn))
           //     {
           //         cmd.CommandType = System.Data.CommandType.StoredProcedure;
           //         cmd.CommandTimeout = 120;
           //         cmd.Parameters.AddWithValue("@AccountID", accountId);

           //         SqlDataReader dr = cmd.ExecuteReader();
           //         while (dr.Read())
           //         {
           //             details.name = dr["Name"].ToString();
           //         }

           //         for (var i = 0; i < 5; i++)
           //         {
           //             dr.NextResult();
           //         }

           //         while (dr.Read())
           //         {
           //             if (!string.IsNullOrEmpty(dr["ApplicationID"].ToString()) && int.Parse(dr["ApplicationID"].ToString()) == appId && dr["RoleName"].ToString() == "Admin")
           //             {
           //                 details.isAdmin = true;
           //             }
           //         }
           //     }
           // }
            return details;
        }

    }
}