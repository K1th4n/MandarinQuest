using System;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ScheduleSessions : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Instructor")
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnSaveSession_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO ClassSessions (ClassID, SessionDate, StartTime, EndTime) VALUES (@cid,@d,@s,@e)", con);

            cmd.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);
            cmd.Parameters.AddWithValue("@d", txtSessionDate.Text);
            cmd.Parameters.AddWithValue("@s", txtStartTime.Text);
            cmd.Parameters.AddWithValue("@e", txtEndTime.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            Response.Write("<script>alert('Session Scheduled!');</script>");
        }
    }
}
