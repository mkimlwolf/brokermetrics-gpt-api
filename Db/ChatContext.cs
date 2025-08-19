using LoneWolf.Events.Core.Models;
using LoneWolf.Models.Authentication.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Reflection;

namespace BrokerMetrics.Gpt.Api.Db
{
    public interface IChatContext : IDbContext
    {
        public DbSet<OpenAiChatHistory> ChatHistories { get; set; }
        protected DatabaseFacade Database { get; }
        public IQueryable<T> Query<T>(FormattableString sql);
    }

    public class ChatContext : DbContext, IChatContext
    {
        public ChatContext(DbContextOptions<ChatContext> options) : base(options) { }

        public virtual DbSet<OpenAiChatHistory> ChatHistories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OpenAiChatHistory>();
        }

        public IQueryable<T> Query<T>(FormattableString sql)
        {
            return Database.SqlQuery<T>(sql);
        }

        public async Task<OpenAiChatHistory?> GetChatHistoryAsync(Guid guid)
        {
            return await ChatHistories.Where(chat => chat.Id == guid).SingleOrDefaultAsync();
        }

        public async Task SaveChatHistoryAsync(OpenAiChatHistory chatHistory)
        {
            var exists = await GetChatHistoryAsync(chatHistory.Id);
            if (exists == null)
                await ChatHistories.AddAsync(chatHistory);
            else
            {
                exists.MessageList = chatHistory.MessageList;
                exists.CreatedTimestamp = chatHistory.CreatedTimestamp;
            }
            await this.SaveChangesAsync();
        }
    }
}
