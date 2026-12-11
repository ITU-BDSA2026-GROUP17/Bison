using System.ComponentModel.DataAnnotations;

using Bison.Database.Services;
using Bison.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bison.Razor.Pages;

[Authorize]
public partial class AboutMeModel(
    IUserService userService,
    UserManager<User> userManager,
    ILogger<ObservationModel> logger
) : PageModel
{
    private readonly IUserService _userService = userService;
    private readonly ILogger<ObservationModel> _logger = logger;

    public List<(string, string?)> Values = [];
    public List<(int, int)> ObservationIds = [];
    public List<(int, int)> CommentIds = [];
    public List<(int, int)> ProposalIds = [];

    public async Task<ActionResult> OnGet()
    {
        BisonLogger.LogRequestWithParams(_logger, "GET", "AboutMe", []);

        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Forbid();
        }

        var userData = await _userService.GetUserDataAsync(user.Id);

        ObservationIds = [.. userData.PostIds.Where(p => p.Item3 == "Observation").Select(p => (p.Item1, p.Item2))];
        CommentIds = [.. userData.PostIds.Where(p => p.Item3 == "Comment").Select(p => (p.Item1, p.Item2))];
        ProposalIds = [.. userData.PostIds.Where(p => p.Item3 == "Proposal").Select(p => (p.Item1, p.Item2))];

        Values.Add(("Id", userData.Id));
        Values.Add(("Name", userData.Name));
        Values.Add(("Username", userData.Username));
        Values.Add(("GitHubConnection", userData.GitHubConnection));
        Values.Add(("Email", userData.Email));

        BisonLogger.ReturningPage(_logger);
        return Page();
    }
}
