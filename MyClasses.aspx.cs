using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class MyClasses : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure student is logged in
            if (Session["UserID"] == null || Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadMyClasses();
            }
        }

        private void LoadMyClasses()
        {
            string q = @"SELECT Classes.ClassID, Classes.ClassName, Classes.Description
                         FROM Enrollments
                         JOIN Classes ON Enrollments.ClassID = Classes.ClassID
                         WHERE Enrollments.UserID = @uid";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserID"].ToString());

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvMyClasses.DataSource = dt;
            dgvMyClasses.DataBind();
        }

        protected void btnOpenClass_Click(object sender, EventArgs e)
        {
            if (dgvMyClasses.SelectedRow != null)
            {
                string classID = dgvMyClasses.SelectedRow.Cells[0].Text;
                Session["SelectedClassID"] = classID;
                Response.Redirect("LessonView.aspx");
            }
        }
    }
}
