using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace PLC_ver1
{
    public class LogHelper
    {
        public void WriteWCSLog(TaskInfo t, SqlConnection conn, string action, string errMsg = "" )
        {
            if (t == null)
            {
                t = new TaskInfo
                {
                    compid = "",
                    siteid = "",
                    wcstono = "",
                    wcstosno = 0,
                    materid = ""
                };
            }

            string sql = @"
            INSERT INTO WCS_OperationLog
            (compid, siteid, wcsmno, wcssno, materid, logtype, errorMsg,
             platform)
            VALUES
            (@compid, @siteid, @wcsmno, @wcssno, @materid, @logtype, @errorMsg,
             @platform)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@compid", t.compid);
                cmd.Parameters.AddWithValue("@siteid", t.siteid);
                cmd.Parameters.AddWithValue("@wcsmno", t.wcstono);
                cmd.Parameters.AddWithValue("@wcssno", t.wcstosno);
                cmd.Parameters.AddWithValue("@materid", t.materid);
                cmd.Parameters.AddWithValue("@logtype", action);
                cmd.Parameters.AddWithValue("@errorMsg", errMsg);
                cmd.Parameters.AddWithValue("@platform", "exe");

                cmd.ExecuteNonQuery();
            }
        }
    }
}
