using CustomerServiceChat.Sql;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CustomerServiceChat.IntegrationTests.Persistence;

public sealed class SupportModelTests
{
    [Theory]
    [InlineData(50)]
    [InlineData(2000)]
    public void Length_counts_graphemes_without_modifying_the_original(int limit)
    {
        var value = string.Concat(Enumerable.Repeat("🌏e\u0301", limit / 2));
        Assert.Equal(value, TextStorage.WithinLimit(value, limit));
        Assert.Throws<ArgumentException>(() => TextStorage.WithinLimit(value + "!", limit));
    }

    [Fact]
    public void Registration_is_scoped_and_never_uses_the_legacy_setting()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "unused"
        }).Build();
        using var provider = new ServiceCollection().AddSupportSql(config).BuildServiceProvider();
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        var db = first.ServiceProvider.GetRequiredService<SupportDbContext>();
        Assert.Same(db, first.ServiceProvider.GetRequiredService<SupportDbContext>());
        Assert.NotSame(db, second.ServiceProvider.GetRequiredService<SupportDbContext>());
        Assert.True(db.Database.IsSqlServer());
        Assert.True(string.IsNullOrEmpty(db.Database.GetConnectionString()));
    }

    [Fact]
    public void Migrations_are_additive_restricted_to_support_and_match_the_model()
    {
        using var db = new SupportDesignTimeFactory().CreateDbContext([]);
        Assert.False(db.Database.HasPendingModelChanges());
        var script = db.GetService<IMigrator>().GenerateScript();
        Assert.Contains("[support].[__EFMigrationsHistory]", script);
        Assert.DoesNotContain("[dbo]", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DROP ", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("CASCADE", script, StringComparison.OrdinalIgnoreCase);
        Assert.All(db.Model.GetEntityTypes(), type =>
        {
            Assert.Equal("support", type.GetSchema());
            Assert.All(type.GetForeignKeys(), fk => Assert.Equal(DeleteBehavior.NoAction, fk.DeleteBehavior));
        });
    }
}
