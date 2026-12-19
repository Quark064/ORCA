using Microsoft.Extensions.Logging;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using ORCA.Main.Bosses;
using ORCA.Main.Extensions;

namespace ORCA.Main.Modules;


[SlashCommand("s3", "Use Splatnet3 features [must have an active NSO subscription and Splatoon 3].")]
public class Splatoon3Module(
    AccountTokenBoss tokens,
    SessionBoss sb,
    ILogger<AccountModule> logger)
    : ApplicationCommandModule<ApplicationCommandContext>
{
    private readonly AccountTokenBoss _tokens = tokens;
    private readonly SessionBoss _sb = sb;

    private readonly ILogger _logger = logger;

    [SubSlashCommand("debug", "Temp token debugging function.")]
    public async Task GetPlaytime()
    {
        await Context.Interaction.Defer();

        var userId = Context.User.Id;
        var dmChannel = await Context.User.GetDMChannelAsync();
        var session = _sb.GetSession(userId);

        await _tokens.ValidateBulletTokenAsync(userId, dmChannel, session);

        await Context.Interaction.SendReplyDeferredAsync("Okay");
    }
}