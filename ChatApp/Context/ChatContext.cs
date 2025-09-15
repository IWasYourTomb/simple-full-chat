using ChatApp.Model;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Context;

public class ChatContext : DbContext
{
    public ChatContext(DbContextOptions<ChatContext> options) : base(options)
    {
    }
    
    public DbSet<ChatRoom> Rooms { get; set; }
    public DbSet<Message> Messages { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ChatRoom>().HasData(
            new ChatRoom { Id = 1, Name = "Общая" },
            new ChatRoom { Id = 2, Name = "Тестовая" }
        );
    }
}