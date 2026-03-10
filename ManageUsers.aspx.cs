using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ManageUsers : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only Admin allowed
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UserID, FullName, Email FROM Users", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvUsers.DataSource = dt;
            dgvUsers.DataBind();
        }

        protected void dgvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtUserName.Text = dgvUsers.SelectedRow.Cells[1].Text;
            txtUserEmail.Text = dgvUsers.SelectedRow.Cells[2].Text;
            Session["SelectedUserID"] = dgvUsers.SelectedRow.Cells[0].Text;
        }

        protected void btnEditUser_Click(object sender, EventArgs e)
        {
            if (Session["SelectedUserID"] == null) return;

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET FullName=@n, Email=@e WHERE UserID=@id", con);

            cmd.Parameters.AddWithValue("@n", txtUserName.Text);
            cmd.Parameters.AddWithValue("@e", txtUserEmail.Text);
            cmd.Parameters.AddWithValue("@id", Session["SelectedUserID"]);

            cmd.ExecuteNonQuery();
            con.Close();

            LoadUsers();
        }

        protected void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (Session["SelectedUserID"] == null) return;

            con.Open();

            SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID=@id", con);
            cmd.Parameters.AddWithValue("@id", Session["SelectedUserID"]);
            cmd.ExecuteNonQuery();

            con.Close();
            LoadUsers();
        }
    }
}
