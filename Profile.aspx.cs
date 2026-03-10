using System;
using System.Data.SqlClient;

namespace MandarinQuest
{
    public partial class Profile : System.Web.UI.Page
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
                LoadProfile();
            }
        }

        void LoadProfile()
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT FullName, Email FROM Users WHERE UserID=@uid", con);
            cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtProfileName.Text = dr["FullName"].ToString();
                txtProfileEmail.Text = dr["Email"].ToString();
            }

            dr.Close();
            con.Close();
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("UPDATE Users SET FullName=@n WHERE UserID=@uid", con);
            cmd.Parameters.AddWithValue("@n", txtProfileName.Text);
            cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

            cmd.ExecuteNonQuery();
            con.Close();

            Response.Write("<script>alert('Profile updated successfully!');</script>");
        }

        protected void btnBackDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("StudentPage.aspx");
        }
    }
}
