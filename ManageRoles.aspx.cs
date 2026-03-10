using System;
using System.Data;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class ManageRoles : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename=|DataDirectory|\MandarinQuest.mdf;
        Integrated Security=True;");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadUsers();
                LoadRoles();
            }
        }

        void LoadUsers()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT UserID, FullName, Email FROM Users", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvRoles.DataSource = dt;
            dgvRoles.DataBind();
        }

        void LoadRoles()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT RoleID, RoleName FROM Roles", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            ddlRoles.DataSource = dt;
            ddlRoles.DataTextField = "RoleName";
            ddlRoles.DataValueField = "RoleID";
            ddlRoles.DataBind();
        }

        protected void dgvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["SelectedUserID"] = dgvRoles.SelectedRow.Cells[0].Text;
        }

        protected void btnAssignRole_Click(object sender, EventArgs e)
        {
            if (Session["SelectedUserID"] == null) return;

            con.Open();

            // Remove old role
            SqlCommand del = new SqlCommand("DELETE FROM UserRoles WHERE UserID=@uid", con);
            del.Parameters.AddWithValue("@uid", Session["SelectedUserID"]);
            del.ExecuteNonQuery();

            // Assign new role
            SqlCommand ins = new SqlCommand(
            "INSERT INTO UserRoles (UserID, RoleID) VALUES (@uid,@rid)", con);

            ins.Parameters.AddWithValue("@uid", Session["SelectedUserID"]);
            ins.Parameters.AddWithValue("@rid", ddlRoles.SelectedValue);

            ins.ExecuteNonQuery();
            con.Close();

            Response.Write("<script>alert('Role Updated!');</script>");
        }
    }
}
