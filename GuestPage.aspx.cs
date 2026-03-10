using System;
using System.Web.UI;

namespace MandarinQuest
{
    public partial class GuestPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Nothing needed yet for guest load
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }

        protected void btnBrowseClasses_Click(object sender, EventArgs e)
        {
            Response.Redirect("ClassListing.aspx");
        }

        protected void btnPreviewLessons_Click(object sender, EventArgs e)
        {
            Response.Redirect("LessonPreview.aspx");
        }
    }
}
