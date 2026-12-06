/****************************
 * Logout.cshtml.cs
 ****************************/
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Pages.Account
{
    /// <summary>
    /// Logout page for the CsfMetaWithIds Razor Web App
    /// </summary>
    public partial class LogoutModel
        : PageModel
    {

        #region Instance Methods
        public async Task<IActionResult> OnPostAsync()
        {
            await HttpContext.SignOutAsync("CsfMetaWithIdsAuth");
            return RedirectToPage("/Index");
        }

        #endregion
    }
}
