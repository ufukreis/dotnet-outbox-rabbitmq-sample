using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using OutboxSample.Api.Data;

#nullable disable

namespace OutboxSample.Api.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.6")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("OutboxSample.Api.Entities.Order", builder =>
        {
            builder.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uuid");

            builder.Property<decimal>("Amount")
                .HasPrecision(18, 2)
                .HasColumnType("numeric(18,2)");

            builder.Property<DateTime>("CreatedAt")
                .HasColumnType("timestamp with time zone");

            builder.Property<string>("CustomerNo")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("character varying(50)");

            builder.Property<string>("Status")
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnType("character varying(30)");

            builder.HasKey("Id");

            builder.HasIndex("CreatedAt");

            builder.ToTable("Orders");
        });

        modelBuilder.Entity("OutboxSample.Api.Entities.OutboxMessage", builder =>
        {
            builder.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uuid");

            builder.Property<string>("Error")
                .HasMaxLength(2000)
                .HasColumnType("character varying(2000)");

            builder.Property<string>("EventType")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("character varying(200)");

            builder.Property<DateTime?>("LastAttemptOn")
                .HasColumnType("timestamp with time zone");

            builder.Property<DateTime>("OccurredOn")
                .HasColumnType("timestamp with time zone");

            builder.Property<string>("Payload")
                .IsRequired()
                .HasColumnType("text");

            builder.Property<DateTime?>("ProcessedOn")
                .HasColumnType("timestamp with time zone");

            builder.Property<int>("RetryCount")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasDefaultValue(0);

            builder.HasKey("Id");

            builder.HasIndex("OccurredOn");

            builder.HasIndex("ProcessedOn");

            builder.ToTable("OutboxMessages");
        });
#pragma warning restore 612, 618
    }
}
