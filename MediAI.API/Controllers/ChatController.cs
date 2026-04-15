using AutoMapper;
using MediAI.API.Core.DTOs.Chat;
using MediAI.API.Core.Interfaces;
using MediAI.API.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly IMapper _mapper;

        public ChatController(IChatService chatService, IMapper mapper)
        {
            _chatService = chatService;
            _mapper = mapper;
        }

        [HttpGet("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var contacts = await _chatService.GetChatContactsAsync(userId);
            
            var contactsDto = contacts.Select(c => new { c.Id, c.FullName, c.Role });
            return Ok(contactsDto);
        }

        [HttpGet("history/{contactId}")]
        public async Task<IActionResult> GetHistory(Guid contactId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var messages = await _chatService.GetChatHistoryAsync(userId, contactId);
            
            return Ok(_mapper.Map<IEnumerable<MessageDto>>(messages));
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var message = new ChatMessage
            {
                SenderId = userId,
                ReceiverId = dto.ReceiverId,
                Content = dto.Content
            };
            
            await _chatService.SendMessageAsync(message);
            
            // Re-fetch to get user names for DTO mapping if necessary
            // Simplified here:
            return Ok(new { Message = "Message sent successfully.", MessageId = message.Id });
        }
    }
}
