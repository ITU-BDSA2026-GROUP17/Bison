using System.ComponentModel.DataAnnotations;

using Bison.Database.Services;
using Bison.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bison.Razor.Pages;

[RequestFormLimits(MultipartBodyLengthLimit = 33_554_432)]
public class CreateObservationInputModel
{
    [Required]
    [StringLength(
        512,
        ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
        MinimumLength = 4)
    ]
    [DataType(DataType.Text)]
    [Display(Name = "Observation")]
    public string Observation { get; set; } = default!;

    [Required]
    [DataType(DataType.Text)]
    [Display(Name = "Taxonomy")]
    public string TaxonId { get; set; } = default!;

    [DataType(DataType.Upload)]
    [Validators.ContentHeader(
        "image/png,image/jpeg,image/gif", // make sure to update accept in .cshtml if it changes
        ErrorMessage = "Photo must be a png, jpeg, or gif.")
    ]
    [Validators.FileSize(
        5_242_880, // 5MB
        ErrorMessage = "Your photo must be less than 5 megabytes"
    )]
    public IFormFile? Photo { get; set; } = default;


    [DataType(DataType.Text)]
    [Display(Name = "License")]
    public License? License { get; set; } = default!;
}

public partial class PublicModel(
    IObservationService service,
    ITaxonService taxonService,
    ILogger<PublicModel> logger,
    UserManager<User> userService,
    SignInManager<User> signInManager,
    IConfiguration options
) : PageModel
{
    internal static readonly int PAGE_SIZE = 32;

    private readonly IObservationService _service = service;
    private readonly ITaxonService _taxonService = taxonService;
    private readonly ILogger<PublicModel> _logger = logger;

    private readonly UserManager<User> _userManager = userService;
    private readonly SignInManager<User> _signInManager = signInManager;

    private readonly string _pictureBasePath = options.GetValue<string>("PictureBasePath")!;

    public string? BackwardUrl;
    public string? ForwardUrl;
    public List<ObservationDTO>? Observations { get; set; }
    public List<SelectListItem> Taxons { get; set; } = [];
    public List<SelectListItem> Licenses { get; set; } = [];

    [BindProperty]
    public CreateObservationInputModel Input { get; set; } = default!;

    public async Task<ActionResult> OnGet([FromQuery] int page = 0, [FromQuery] string taxonId = "")
    {
        BisonLogger.LogRequestWithParams(_logger, "GET", "Public", [page, taxonId]);

        if (User.Identity is not null && User.Identity.IsAuthenticated)
        {
            Taxons = [..
                (await _taxonService.GetTaxonsAsync())
                .Where(t => t.VernacularName != null)
                .Select(t => new SelectListItem(t.VernacularName, t.DwCId))
            ];
            Licenses = [..
                Enum.GetValues<License>().ToList()
                .Select((l) => new SelectListItem(EnumExtensions.ToNameString(l), ((int)l).ToString()))
           ];
        }

        page = page < 2 ? 1 : page;

        if (page > 1)
        {
            BackwardUrl = $"/?page={page - 1}";
            if (taxonId != "")
            {
                BackwardUrl += $"&taxonId={taxonId}";
            }
        }

        try
        {
            LogGetByTaxonId(_logger, page, taxonId);
            Observations = await _service.GetObservationsByTaxonAsync(taxonId, PAGE_SIZE, PAGE_SIZE * (page - 1));
        }
        catch
        {
            LogGetWithoutTaxonId(_logger, page);
            Observations = page < 2
                ? await _service.GetObservationsAsync(PAGE_SIZE)
                : await _service.GetObservationsAsync(PAGE_SIZE, PAGE_SIZE * (page - 1));
        }

        if (Observations.Count == PAGE_SIZE)
        {
            ForwardUrl = $"/?page={page + 1}";
            if (taxonId != "")
            {
                ForwardUrl += $"&taxonId={taxonId}";
            }
        }

        BisonLogger.ReturningPage(_logger);
        return Page();
    }

    public async Task<ActionResult> OnPostAsync([FromQuery] int page = 0, [FromQuery] string taxonId = "")
    {
        BisonLogger.LogRequestWithParams(_logger, "POST", "Public", [page, taxonId, Input.Observation, Input.TaxonId, Input.Photo, Input.License]);

        var userId = _userManager.GetUserId(User);
        if (!_signInManager.IsSignedIn(User) || userId is null)
            return Forbid();

        if (!ModelState.IsValid)
            return await OnGet(page, taxonId);

        var taxon = await _taxonService.GetTaxonById(Input.TaxonId);
        if (taxon is null)
        {
            BisonLogger.LogInvalidTaxon(_logger, Input.TaxonId);
            ModelState.AddModelError("Input.TaxonId", "Invalid taxonomy chosen, please choose another.");
            return await OnGet(page, taxonId ?? "");
        }

        BisonLogger.LogIsValidModel(_logger);

        string? picturePath = null;

        try
        {
            if (Input.Photo is { Length: > 0 })
            {
                var ext = Path.GetExtension(Input.Photo.FileName)
                    .ToLowerInvariant()
                    .Replace(".", string.Empty);
                var guid = Guid.NewGuid();

                Directory.CreateDirectory(_pictureBasePath);
                var path = Path.Combine(_pictureBasePath, $"{guid}.{ext}");

                await using var stream = System.IO.File.Create(path);
                await Input.Photo.CopyToAsync(stream);
                picturePath = $"{guid}.{ext}";
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        Bison.Models.License? license = null;

        if (picturePath != null)
        {
            if (Input.License == null)
            {
                ModelState.AddModelError("Input.License", "A License must be chosen when a picture is attached.");
                return await OnGet(page, taxonId);
            }
            else
            {
                license = Input.License;
                Console.WriteLine("Picture allowed and license ", EnumExtensions.ToNameString(license), " was selected");
                LogSelectLicense(_logger, EnumExtensions.ToNameString(license));
            }
        }
        var obs = await _service.CreateObservationAsync(userId, taxon.DwCId, Input.Observation, picturePath, license);


        LogCreatedObservation(_logger, obs.Id);

        Input = default!;
        ModelState.Clear();

        BisonLogger.ReturningPage(_logger);
        return await OnGet(0, "");
    }

    [LoggerMessage(Level = LogLevel.Trace, Message = "Trying to get observations, by taxonId '{taxonId}', on page {page}")]
    public static partial void LogGetByTaxonId(ILogger logger, int page, string taxonId);

    [LoggerMessage(Level = LogLevel.Trace, Message = "Failed to get observations filtered by taxon, defaulting to getting all observations on page {page}")]
    public static partial void LogGetWithoutTaxonId(ILogger logger, int page);

    [LoggerMessage(Level = LogLevel.Trace, Message = "Created observation with id {obsId}")]
    public static partial void LogCreatedObservation(ILogger logger, int obsId);
    [LoggerMessage(Level = LogLevel.Trace, Message = "Picture allowed and license {licenseName} was selected")]
    public static partial void LogSelectLicense(ILogger logger, string licenseName);

}
