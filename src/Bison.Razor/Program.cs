using Bison.Database;
using Bison.Database.Services;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

using var tempLoggerFactory = LoggerFactory.Create(logging =>
    logging
    .AddConfiguration(builder.Configuration.GetSection("Logging"))
    .AddConsole()
);
var logger = tempLoggerFactory.CreateLogger<Program>();

// Add services to the container.
logger.LogTrace("Adding Razor Pages");
builder.Services.AddRazorPages();

logger.LogTrace("Adding options");
builder.Services
    .AddOptions<PictureRepositorySettings>()
    .Bind(builder.Configuration.GetSection(PictureRepositorySettings.ConfigurationSectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.PostConfigure<PictureRepositorySettings>(options =>
    {
        // If we are in dev, and basepath is has the special variable "%ROOT%" in it.
        // Replace said variable with the directory that contains the solution file.
        if (
            builder.Environment.IsDevelopment() &&
            options.BasePath.Contains("%ROOT%")
        )
        {
            var root = Environment.CurrentDirectory;
            while (!File.Exists(Path.Combine(root, "Bison.sln")))
            {
                // Continue upwards till we find solution file at (root)/Bison.sln.
                root = Path.GetDirectoryName(root)!;
            }
            options.BasePath = options.BasePath.Replace("%ROOT%", root);
        }
    });

logger.LogTrace("Adding DbContext");
builder.Services.AddDbContext<BisonDbContext>((options) =>
    {
        if (
            builder.Configuration["BISONDBPATH"] is string dbPath &&
            (
                !File.Exists(dbPath) ||
                !File.GetAttributes(dbPath).HasFlag(FileAttributes.Directory)
            )
        )
        {
            // If db path exists and it is NOT a directory, ensure it is created
            // and then let ef core use that for sqlite.
            if (Path.GetDirectoryName(dbPath) is string dirPath)
            {
                _ = Directory.CreateDirectory(dirPath);
                // Ensures the directory of the file exists SQLite will fail with error 14.
            }
            _ = options.UseSqlite($"Data Source={dbPath}");
        }
        else
        {
            var tempPath = Path.Join(Path.GetTempPath(), "bison.db");
            logger.LogWarning("Using temporary database at {tempPath}", tempPath);
            _ = options.UseSqlite($"Data Source={tempPath}");
        }
    });
logger.LogTrace("Adding Identity");
builder.Services.AddDefaultIdentity<Bison.Models.User>(options =>
        options.SignIn.RequireConfirmedAccount = true
    ).AddEntityFrameworkStores<BisonDbContext>();
logger.LogTrace("Adding Repositories");
builder.Services.AddScoped<IDatabaseRepository, DatabaseRepository>();
builder.Services.AddScoped<IPictureRepository, PictureRepository>();
logger.LogTrace("Adding Services");
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaxonService, TaxonService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IObservationService, ObservationService>();
builder.Services.AddScoped<IProposalService, ProposalService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IPictureService, PictureService>();

builder.Services.AddAuthentication()
    .AddGitHub(o =>
    {
        o.ClientId = builder.Configuration["authentication:github:clientId"] ?? "";
        o.ClientSecret = builder.Configuration["authentication:github:clientSecret"] ?? "";
        o.CallbackPath = "/signin-github";
    });

logger.LogDebug("Building WebApplication");
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    logger.LogTrace("Getting DbContext to migrate and seed");
    using var context = scope.ServiceProvider.GetRequiredService<BisonDbContext>();

    logger.LogTrace("Will migrate any remaining migrations");
    context.Database.Migrate();
    logger.LogTrace("Will seed database (if needed)");
    DbSeeder.SeedDatabase(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    logger.LogInformation("Production Environment Detected");
    _ = app.UseExceptionHandler("/Error")
        .UseHsts();
}

logger.LogTrace("Setting up HTTPS and static files");
app.UseHttpsRedirection();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var settings = scope.ServiceProvider.GetRequiredService<IOptions<PictureRepositorySettings>>();

    // Ensure PictureBasePath folder exists.
    _ = Directory.CreateDirectory(settings.Value.BasePath);

    // Setup static files for pictures path, so /pictures/(picturePathFromDb) returns the exact picture.
    _ = app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(settings.Value.BasePath),
        RequestPath = "/pictures"
    });
}

logger.LogTrace("Setting up HTTP routing");
app.UseRouting();

logger.LogTrace("Setting up Authentication");
app.UseAuthentication();
app.UseAuthorization();

logger.LogTrace("Mapping Razor Pages");
app.MapRazorPages();
logger.LogTrace("Starting App");
app.Run();
