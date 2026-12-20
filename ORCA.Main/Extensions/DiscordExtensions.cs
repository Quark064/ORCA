using NetCord;
using NetCord.Rest;

namespace ORCA.Main.Extensions;

public static class DiscordExtensions
{
    extension(Interaction interaction)
    {
        public async Task Defer(bool ephemeral = false)
        {
            MessageFlags? flags = null;
            if (ephemeral)
            {
                flags = MessageFlags.Ephemeral;
            }
            
            await interaction.SendResponseAsync(
                InteractionCallback.DeferredMessage(flags)
            );
        }

        public async Task SendReplyDeferredAsync(string msg, bool ephemeral = false)
        {
            await interaction.ModifyResponseAsync(message =>
            {
                message.WithContent(msg);
                if (ephemeral)
                {
                    message.WithFlags(MessageFlags.Ephemeral);
                }
            });
        }

        public async Task SendReplyDeferredAsync(EmbedProperties embed, bool ephemeral = false)
        {
            await interaction.ModifyResponseAsync(message =>
            {
                message.WithEmbeds([embed]);
                if (ephemeral)
                {
                    message.WithFlags(MessageFlags.Ephemeral);
                }
            });
        }
    }

    extension(DMChannel dmChannel)
    {
        public async Task<bool> TryDeleteMessage(ulong messageId)
        {
            try
            {
                await dmChannel.DeleteMessageAsync(messageId);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
