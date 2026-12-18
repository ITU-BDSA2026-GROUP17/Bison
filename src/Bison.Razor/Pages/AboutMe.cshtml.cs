using System.ComponentModel.DataAnnotations;

using Bison.Database.Services;
using Bison.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bison.Razor.Pages;

public enum KeepPostChoices
{
    [Display(Name = "Yes")]
    Yes,
    [Display(Name = "No")]
    No
}

public class DeleteMyDataInputModel
{
    [Required]
    [Display(Name = "Can we keep your posts?")]
    public KeepPostChoices KeepPostChoices { get; set; } = KeepPostChoices.Yes;
}

[Authorize]
public partial class AboutMeModel(
    IUserService userService,
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    ILogger<ObservationModel> logger
) : PageModel
{
    private readonly IUserService _userService = userService;
    private readonly UserManager<User> _userManager = userManager;
    private readonly SignInManager<User> _signInManager = signInManager;
    private readonly ILogger<ObservationModel> _logger = logger;

    public List<(string, string?)> Values = [];
    public List<PostDataDTO> ObservationIds = [];
    public List<PostDataDTO> CommentIds = [];
    public List<PostDataDTO> ProposalIds = [];

    public bool WantsToDelete = false;

    [BindProperty]
    public DeleteMyDataInputModel Input { get; set; } = new();

    public async Task<ActionResult> OnGet([FromQuery] string? delete)
    {
        BisonLogger.LogRequestWithParams(_logger, "GET", "AboutMe", []);

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Forbid();
        }

        var userData = await _userService.GetUserDataAsync(user.Id);

        ObservationIds = [.. userData.PostIds.Where(p => p.Type == "Observation")];
        CommentIds = [.. userData.PostIds.Where(p => p.Type == "Comment")];
        ProposalIds = [.. userData.PostIds.Where(p => p.Type == "Proposal")];

        Values.Add(("Id", userData.Id));
        Values.Add(("Name", userData.Name));
        Values.Add(("Username", userData.Username));
        Values.Add(("GitHubConnection", userData.GitHubConnection));
        Values.Add(("Email", userData.Email));

        // if delete is in query, then user pressed "Forget me!" button
        WantsToDelete = delete is not null;

        BisonLogger.ReturningPage(_logger);
        return Page();
    }

    public async Task<ActionResult> OnPostAsync()
    {
        BisonLogger.LogRequestWithParams(_logger, "POST", "AboutMe", [Input.KeepPostChoices]);

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Forbid();
        }

        if (await _userService.DeleteUserDataAsync(user.Id, Input.KeepPostChoices == KeepPostChoices.Yes))
        {
            await _signInManager.SignOutAsync();
        }

        BisonLogger.ReturningPage(_logger);
        return Redirect("/");
    }
}
