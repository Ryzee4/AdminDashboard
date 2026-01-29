using System.Security.Claims;
using backend.Core.DbContext;
using backend.Core.Dtos.General;
using backend.Core.Dtos.Message;
using backend.Core.Entities;
using backend.Core.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Core.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogService _logService;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessageService(ApplicationDbContext context, ILogService logService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _logService = logService;
            _userManager = userManager;
        }


        public async Task<GeneralServiceResponseDto> CreateNewMessageAsync(ClaimsPrincipal User, CreateMessageDto createMessageDto)
        {
            bool isReceiverUsernameValid = _userManager.Users.Any(q => q.UserName == createMessageDto.ReceiverUserName);

            if (User.Identity.Name == createMessageDto.ReceiverUserName)
            return new GeneralServiceResponseDto()
            {
                Succeeded = false,
                StatusCode = 400,
                Message = "Sender and Receiver cannot be the same"
            };

            if (!isReceiverUsernameValid)
            return new GeneralServiceResponseDto()
            {
                Succeeded = false,
                StatusCode = 400,
                Message = "Receiver Username is not valid"
            };

            Message newMessage = new Message()
            {
                SenderUsername = User.Identity.Name,
                ReceiverUsername = createMessageDto.ReceiverUserName,
                Text = createMessageDto.Text
            };

            await _context.Messages.AddAsync(newMessage);
            await _context.SaveChangesAsync();
            await _logService.SaveNewLog(User.Identity.Name, "Send Message");

            return new GeneralServiceResponseDto()
            {
                Succeeded = true,
                StatusCode = 201,
                Message = "Message saved successfully"
            };
        }

        public async Task<IEnumerable<GetMessageDto>> GetMessagesAsync()
        {
            List<GetMessageDto> messages = await _context.Messages
                .Select(q => new GetMessageDto()
                {
                    Id = q.Id,
                    SenderUserName = q.SenderUsername,
                    ReceiverUserName = q.ReceiverUsername,
                    Text = q.Text,
                    CreatedAt = q.CreatedAt
                })
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return messages;
        }

        public async Task<IEnumerable<GetMessageDto>> GetMyMessagesAsync(ClaimsPrincipal User)
        {
            string loggedInUser = User.Identity.Name;

            List<GetMessageDto> messages = await _context.Messages
                .Where(q => q.SenderUsername == loggedInUser || q.ReceiverUsername == loggedInUser)
                .Select(q => new GetMessageDto()
                {
                    Id = q.Id,
                    SenderUserName = q.SenderUsername,
                    ReceiverUserName = q.ReceiverUsername,
                    Text = q.Text,
                    CreatedAt = q.CreatedAt
                })
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return messages;
        }
    }
}
