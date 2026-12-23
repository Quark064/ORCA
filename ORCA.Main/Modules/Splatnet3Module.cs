using Microsoft.Extensions.Logging;
using NetCord.Services.ApplicationCommands;
using NSA.Network.Core.Splatnet3.Records;
using ORCA.Main.Bosses;
using ORCA.Main.Extensions;

namespace ORCA.Main.Modules;


[SlashCommand("s3", "Use Splatnet3 features [must have an active NSO subscription and Splatoon 3].")]
public class Splatnet3Module(
    TokenBoss tokens,
    SessionBoss sb,
    NetworkingBoss nw,
    DatabaseBoss db,
    ILogger<AccountModule> logger)
    : ApplicationCommandModule<ApplicationCommandContext>
{
    private readonly TokenBoss _tokens = tokens;
    private readonly SessionBoss _sb = sb;
    private readonly NetworkingBoss _nw = nw;
    private readonly DatabaseBoss _db = db;

    private readonly ILogger _logger = logger;

    [SubSlashCommand("debug", "Temp token debugging function.")]
    public async Task GetPlaytime()
    {
        await Context.Interaction.Defer();

        var userId = Context.User.Id;
        var dmChannel = await Context.User.GetDMChannelAsync();
        var session = _sb.GetSession(userId);

        var userInfo = _db.GetUserInfo(userId);
        var bulletToken = await _tokens.GetBulletTokenAsync(userId, dmChannel, session);

        var request = new HistoryRecord
        {
            BulletToken = bulletToken,
            Locale = userInfo.Language
        };
        var response = await _nw.SendGraphQuery<HistoryRecordResponse>(request);

        await Context.Interaction.SendReplyDeferredAsync("Okay");
    }
}
