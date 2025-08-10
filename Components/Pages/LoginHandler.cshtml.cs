using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MudTemplate.Models;

public class LoginHandlerModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public LoginHandlerModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [BindProperty]
    public string EmailOrUsername { get; set; }

    [BindProperty]
    public string Password { get; set; }

    [BindProperty]
    public bool RememberMe { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.FindByNameAsync(EmailOrUsername)
                   ?? await _userManager.FindByEmailAsync(EmailOrUsername);

        if (user != null)
        {
            var result = await _signInManager.PasswordSignInAsync(user.UserName, Password, RememberMe, false);
            if (result.Succeeded)
                return Redirect("/");

            if (result.IsLockedOut)
                return Redirect("/login?error=locked");
            if (result.IsNotAllowed)
                return Redirect("/login?error=notallowed");

            return Redirect("/login?error=invalid");
        }

        return Redirect("/login?error=notfound");
    }
}

