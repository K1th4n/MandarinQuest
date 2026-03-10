using System;
using System.Web.UI;

namespace MandarinQuest
{
    public partial class TeacherPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure instructor is logged in
            if (Session["UserID"] == null || Session["Role"] == null || Session["Role"].ToString() != "Instructor")
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnManageClasses_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageClasses.aspx");
        }

        protected void btnManageLessons_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageLessons.aspx");
        }

        protected void btnUploadMaterials_Click(object sender, EventArgs e)
        {
            Response.Redirect("UploadMaterials.aspx");
        }

        protected void btnScheduleSession_Click(object sender, EventArgs e)
        {
            Response.Redirect("ScheduleSession.aspx");
        }

        protected void btnViewParticipation_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewParticipation.aspx");
        }

        protected void btnLogoutInstructor_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("GuestPage.aspx");
        }
    }
}
