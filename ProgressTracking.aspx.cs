using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ProgressTracking : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only logged-in students allowed
            if (Session["UserID"] == null || Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadProgress();
            }
        }

        private void LoadProgress()
        {
            string q = @"SELECT Lessons.LessonTitle, StudentProgress.Status, StudentProgress.CompletionDate
                         FROM StudentProgress
                         JOIN Lessons ON StudentProgress.LessonID = Lessons.LessonID
                         WHERE StudentProgress.UserID = @uid";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvProgress.DataSource = dt;
            dgvProgress.DataBind();
        }

        protected void dgvProgress_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: You can show more details later if needed
        }

        protected void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentPage.aspx");
        }
    }
}
