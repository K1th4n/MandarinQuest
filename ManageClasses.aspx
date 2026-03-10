using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ManageClasses : System.Web.UI.Page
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

            if (!IsPostBack)
            {
                LoadClasses();
            }
        }

        void LoadClasses()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT ClassID, ClassName, Description FROM Classes WHERE CreatedBy=@uid", con);

            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvInstructorClasses.DataSource = dt;
            dgvInstructorClasses.DataBind();
        }

        protected void dgvInstructorClasses_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtClassName.Text = dgvInstructorClasses.SelectedRow.Cells[1].Text;
            txtDescription.Text = dgvInstructorClasses.SelectedRow.Cells[2].Text;
            Session["SelectedClassID"] = dgvInstructorClasses.SelectedRow.Cells[0].Text;
        }

        protected void btnAddClass_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Classes (ClassName, Description, CreatedBy) VALUES (@n,@d,@u)", con);

            cmd.Parameters.AddWithValue("@n", txtClassName.Text);
            cmd.Parameters.AddWithValue("@d", txtDescription.Text);
            cmd.Parameters.AddWithValue("@u", Session["UserID"]);

            cmd.ExecuteNonQuery();
            con.Close();

            LoadClasses();
        }

        protected void btnEditClass_Click(object sender, EventArgs e)
        {
            if (Session["SelectedClassID"] == null) return;

            con.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE Classes SET ClassName=@n, Description=@d WHERE ClassID=@cid", con);

            cmd.Parameters.AddWithValue("@n", txtClassName.Text);
            cmd.Parameters.AddWithValue("@d", txtDescription.Text);
            cmd.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);

            cmd.ExecuteNonQuery();
            con.Close();

            LoadClasses();
        }

        protected void btnDeleteClass_Click(object sender, EventArgs e)
        {
            if (Session["SelectedClassID"] == null) return;

            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Classes WHERE ClassID=@cid", con);
            cmd.Parameters.AddWithValue("@cid", Session["SelectedClassID"]);
            cmd.ExecuteNonQuery();
            con.Close();

            LoadClasses();
        }
    }
}
