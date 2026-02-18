using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using Chisel.Extensions;
using Chisel.Models;
using MediaBrowser.Common.Api;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.IO;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Extensions;
using MediaBrowser.Controller.MediaEncoding;
using MediaBrowser.Model.Activity;
using MediaBrowser.Model.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Chisel.API;

[ApiController]
[Route("[controller]")]
public class QualityDownloadsController : ControllerBase
{
    private readonly ILibraryManager _libraryManager;
    private readonly IUserManager _userManager;
    private readonly IActivityManager _activityManager;
    private readonly ILocalizationManager _localization;
    private readonly IMediaEncoder _mediaEncoder;

    public QualityDownloadsController(ILibraryManager libraryManager, IUserManager userManager,
        IActivityManager activityManager, ILocalizationManager localization, IMediaEncoder mediaEncoder)
    {
        _libraryManager = libraryManager;
        _userManager = userManager;
        _activityManager = activityManager;
        _localization = localization;
        _mediaEncoder = mediaEncoder;
    }

    [HttpGet("{itemId:guid}")]
    [Authorize(Policy = Policies.Download)]
    public async Task<Results<FileStreamHttpResult, NotFound, BadRequest>> GetQualityDownload(
        [FromRoute, Required] Guid itemId,
        [FromQuery] string quality)
    {
        if (!TranscodeSettings.TryParse(quality, out var settings))
        {
            return TypedResults.BadRequest();
        }

        var userId = User.GetUserId();
        var user = userId.IsEmpty()
            ? null
            : _userManager.GetUserById(userId);


        var item = _libraryManager.GetItemById(itemId);
        if (item is null)
        {
            return TypedResults.NotFound();
        }

        if (user is not null)
        {
            if (!item.CanDownload(user))
            {
                throw new ArgumentException("Item does not support downloading");
            }
        }
        else
        {
            if (!item.CanDownload())
            {
                throw new ArgumentException("Item does not support downloading");
            }
        }

        if (user is not null)
        {
            await LogDownloadAsync(item, user).ConfigureAwait(false);
        }

        // Quotes are valid in linux. They'll possibly cause issues here.
        var filename = Path.GetFileName(item.Path).Replace("\"", string.Empty, StringComparison.Ordinal);

        var filePath = item.Path;
        if (item.IsFileProtocol)
        {
            // PhysicalFile does not work well with symlinks at the moment.
            var resolved = FileSystemHelper.ResolveLinkTarget(filePath, returnFinalTarget: true);
            if (resolved is not null && resolved.Exists)
            {
                filePath = resolved.FullName;
            }
        }

        //TODO: invoke ffmpeg or wrapper services to stream compressed result 
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = _mediaEncoder.EncoderPath,
                Arguments = string.Format(
                    CultureInfo.InvariantCulture,
                    "-i \"{0}\" -vf scale=-2:{1} -b:v {2} -bufsize {2} -f matroska pipe:1",
                    filePath,
                    settings.Value.Resolution.Height,
                    settings.Value.BitRate
                ),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            },
            EnableRaisingEvents = true
        };

        process.Start();

        var outputFilename = Path.GetFileNameWithoutExtension(filename) + ".mkv";

        return TypedResults.File(
            process.StandardOutput.BaseStream,
            "video/x-matroska",
            outputFilename
        );
    }

    private async Task LogDownloadAsync(BaseItem item, User user)
    {
        try
        {
            await _activityManager.CreateAsync(new ActivityLog(
                string.Format(CultureInfo.InvariantCulture,
                    _localization.GetLocalizedString("UserDownloadingItemWithValues"), user.Username, item.Name),
                "UserDownloadingContent",
                User.GetUserId())
            {
                ShortOverview = string.Format(CultureInfo.InvariantCulture,
                    _localization.GetLocalizedString("AppDeviceValues"), User.GetClient(), User.GetDevice()),
                ItemId = item.Id.ToString("N", CultureInfo.InvariantCulture)
            }).ConfigureAwait(false);
        }
        catch
        {
            // Logged at lower levels
        }
    }
}