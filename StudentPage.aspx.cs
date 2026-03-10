using System;
using System.Web.UI;

namespace MandarinQuest
{
    public partial class StudentPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Optional: Check if user is logged in
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnMyClasses_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyClasses.aspx");
        }

        protected void btnSessions_Click(object sender, EventArgs e)
        {
            Response.Redirect("ClassSessions.aspx");
        }

        protected void btnLessons_Click(object sender, EventArgs e)
        {
            Response.Redirect("LessonView.aspx");
        }

        protected void btnMaterials_Click(object sender, EventArgs e)
        {
            Response.Redirect("LearningMaterials.aspx");
        }

        protected void btnProgress_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProgressTracking.aspx");
        }

        protected void btnProfile_Click(object sender, EventArgs e)
        {
            Response.Redirect("Profile.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("GuestPage.aspx");
        }
    }
}
