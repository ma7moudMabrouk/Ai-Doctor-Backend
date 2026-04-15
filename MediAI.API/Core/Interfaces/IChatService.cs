using MediAI.API.Core.Models;

namespace MediAI.API.Core.Interfaces
{
    public interface IChatService
    {
        Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid userId, Guid contactId);
        Task<IEnumerable<AppUser>> GetChatContactsAsync(Guid userId);
        Task<ChatMessage> SendMessageAsync(ChatMessage message);
    }
}
