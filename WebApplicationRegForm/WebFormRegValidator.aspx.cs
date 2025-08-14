using System;
using System.Web.UI;

namespace WebApplicationRegForm
{
    public partial class WebFormRegValidator:System.Web.UI.Page
    {
        protected void Page_Load(object sender,EventArgs e)
        {
            UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None;
        }

        protected void btnSubmit_Click(object sender,EventArgs e)
        {
            if(Page.IsValid)
            {
                // Process the form data
                Response.Write("<script> alert('Registration successful!');</script>");
            }
           
        }
    }
}