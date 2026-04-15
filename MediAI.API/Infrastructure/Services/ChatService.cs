using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;

namespace MediAI.API.Infrastructure.Services
{
    public class ChatService : IChatService
    {
        private readonly IRepository<ChatMessage> _chatRepository;
        private readonly IRepository<AppUser> _userRepository;

        public ChatService(IRepository<ChatMessage> chatRepository, IRepository<AppUser> userRepository)
        {
            _chatRepository = chatRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<ChatMessage>> GetChatHistoryAsync(Guid userId, Guid contactId)
        {
            var messages = await _chatRepository.FindAsync(m => 
                (m.SenderId == userId && m.ReceiverId == contactId) ||
                (m.SenderId == contactId && m.ReceiverId == userId));
                
            return messages.OrderBy(m => m.Timestamp);
        }

        public async Task<IEnumerable<AppUser>> GetChatContactsAsync(Guid userId)
        {
            // Find all distinct users that have exchanged messages with this user
            var messages = await _chatRepository.FindAsync(m => m.SenderId == userId || m.ReceiverId == userId);
            
            var contactIds = messages
                .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToList();
                
            var contacts = new List<AppUser>();
            foreach(var id in contactIds)
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user != null) contacts.Add(user);
            }
            
            return contacts;
        }

        public async Task<ChatMessage> SendMessageAsync(ChatMessage message)
        {
            await _chatRepository.AddAsync(message);
            await _chatRepository.SaveChangesAsync();
            return message;
        }
    }
}
