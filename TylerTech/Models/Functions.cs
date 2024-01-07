using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using static TylerTech.Models.DBModels;
using static TylerTech.Models.ParInfo;

namespace TylerTech.Models
{
    public class Functions
    {

        public static ParInfo getParInfo()
        {
            ParInfo details = new ParInfo();
           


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
        public static int Update()
        {
            int response = 400;
            //using (SqlConnection conn = new SqlConnection(getConnectionStr("qualityAssurance")))
            //{
            //    conn.Open();
            //    using (SqlCommand cmd = new SqlCommand("pr_QASketch_ReleaseUnfinishedTasks", conn))
            //    {
            //        cmd.CommandType = System.Data.CommandType.StoredProcedure;
            //        cmd.CommandTimeout = 120;

            //        cmd.Parameters.AddWithValue("@AccountId", accountId);

            //        try
            //        {
            //            cmd.ExecuteNonQuery();
            //            response = 200;
            //        }
            //        catch
            //        { }
            //    }
            //}
            return response;
        }
    }
}