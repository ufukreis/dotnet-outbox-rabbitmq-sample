using Microsoft.EntityFrameworkCore;
using OutboxSample.Api.Entities;

namespace OutboxSample.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.ToTable("Orders");

            builder.HasKey(order => order.Id);

            builder.Property(order => order.CustomerNo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(order => order.Amount)
                .HasPrecision(18, 2);

            builder.Property(order => order.Status)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(order => order.CreatedAt)
                .IsRequired();

            builder.HasIndex(order => order.CreatedAt);
        });

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.ToTable("OutboxMessages");

            builder.HasKey(message => message.Id);

            builder.Property(message => message.EventType)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(message => message.Payload)
                .IsRequired();

            builder.Property(message => message.OccurredOn)
                .IsRequired();

            builder.Property(message => message.RetryCount)
                .HasDefaultValue(0);

            builder.Property(message => message.Error)
                .HasMaxLength(2_000);

            builder.HasIndex(message => message.OccurredOn);
            builder.HasIndex(message => message.ProcessedOn);
        });
    }
}
