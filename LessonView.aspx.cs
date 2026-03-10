using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class LessonView : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadLessons();
            }
        }

        void LoadLessons()
        {
            string q = "SELECT LessonID, LessonTitle FROM Lessons WHERE ClassID=@cid";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            lstLessons.DataSource = dt;
            lstLessons.DataTextField = "LessonTitle";   // what user sees
            lstLessons.DataValueField = "LessonID";     // hidden value
            lstLessons.DataBind();
        }

        protected void lstLessons_SelectedIndexChanged(object sender, EventArgs e)
        {
            string lessonID = lstLessons.SelectedValue;

            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT LessonContent FROM Lessons WHERE LessonID=@lid", con);
            cmd.Parameters.AddWithValue("@lid", lessonID);

            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                rtbLessonContent.Text = result.ToString();
            }

            con.Close();
            Session["SelectedLessonID"] = lessonID;
        }

        protected void btnMarkComplete_Click(object sender, EventArgs e)
        {
            if (Session["SelectedLessonID"] == null)
            {
                Response.Write("<script>alert('Select a lesson first');</script>");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO StudentProgress (UserID, LessonID, Status, CompletionDate) VALUES (@uid,@lid,'Completed',GETDATE())", con);

            cmd.Parameters.AddWithValue("@uid", Session["UserID"]);
            cmd.Parameters.AddWithValue("@lid", Session["SelectedLessonID"]);

            cmd.ExecuteNonQuery();
            con.Close();

            Response.Write("<script>alert('Lesson marked complete!');</script>");
        }
    }
}
