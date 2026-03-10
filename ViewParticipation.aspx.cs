using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ViewParticipation : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only instructors allowed
            if (Session["Role"] == null || Session["Role"].ToString() != "Instructor")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadParticipation();
            }
        }

        private void LoadParticipation()
        {
            string q = @"SELECT Users.FullName, ClassSessions.SessionDate,
                                ClassSessionParticipation.JoinTime
                         FROM ClassSessionParticipation
                         JOIN Users ON ClassSessionParticipation.UserID = Users.UserID
                         JOIN ClassSessions ON ClassSessionParticipation.SessionID = ClassSessions.SessionID
                         WHERE ClassSessions.ClassID = @cid";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvParticipation.DataSource = dt;
            dgvParticipation.DataBind();
        }

        protected void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("TeacherPage.aspx");
        }
    }
}
