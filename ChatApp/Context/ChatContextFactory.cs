using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ChatApp.Context;

public class ChatContextFactory : IDesignTimeDbContextFactory<ChatContext>
{
    public ChatContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ChatContext>();
        optionsBuilder.UseSqlServer(
            "Server=127.0.0.1,1433;Database=ChatDb;User Id=sa;Password=YourStrong!Pass123;TrustServerCertificate=True;");

        return new ChatContext(optionsBuilder.Options);
    }
}