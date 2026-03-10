using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ClassSessions : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadSessions();
            }
        }

        void LoadSessions()
        {
            string q = @"SELECT SessionID, SessionDate, StartTime, EndTime
                         FROM ClassSessions
                         WHERE ClassID = @cid";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvSessions.DataSource = dt;
            dgvSessions.DataBind();
        }

        protected void btnJoinSession_Click(object sender, EventArgs e)
        {
            if (dgvSessions.SelectedRow != null)
            {
                string sessionID = dgvSessions.SelectedRow.Cells[0].Text;

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "INSERT INTO ClassSessionParticipation (SessionID, UserID, JoinStatus) VALUES (@sid,@uid,'Joined')", con);

                cmd.Parameters.AddWithValue("@sid", sessionID);
                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

                cmd.ExecuteNonQuery();
                con.Close();

                Response.Write("<script>alert('Session Joined!');</script>");
            }
        }
    }
}
