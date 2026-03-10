using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ManageLessons : System.Web.UI.Page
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
                LoadLessons();
            }
        }

        private void LoadLessons()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT LessonID, LessonTitle FROM Lessons WHERE ClassID=@cid", con);

            da.SelectCommand.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvInstructorLessons.DataSource = dt;
            dgvInstructorLessons.DataBind();
        }

        // Rename Button1 to btnAddLesson in aspx
        protected void Button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Lessons (ClassID, LessonTitle, ContentPath) VALUES (@cid,@t,@c)", con);

            cmd.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);
            cmd.Parameters.AddWithValue("@t", txtLessonTitle.Text);
            cmd.Parameters.AddWithValue("@c", path);

            cmd.ExecuteNonQuery();
            con.Close();

            LoadLessons();
        }
    }
}
