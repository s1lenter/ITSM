using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetClass> AssetClasses => Set<AssetClass>();
    public DbSet<AssetAttribute> AssetAttributes => Set<AssetAttribute>();
    public DbSet<AssetAttributeValue> AssetAttributeValues => Set<AssetAttributeValue>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Stage> Stages => Set<Stage>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Reference> References => Set<Reference>();
    public DbSet<ReferenceValue> ReferenceValues => Set<ReferenceValue>();
    public DbSet<AssetMovement> AssetMovements => Set<AssetMovement>();
    public DbSet<AssetHistory> AssetHistories => Set<AssetHistory>();
    public DbSet<MoveType> MoveTypes => Set<MoveType>();
    public DbSet<EventType> EventTypes => Set<EventType>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketType> TicketTypes => Set<TicketType>();
    public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();
    public DbSet<TicketStatusTransition> TicketStatusTransitions => Set<TicketStatusTransition>();
    public DbSet<Criticality> Criticalities => Set<Criticality>();
    public DbSet<FormField> FormFields => Set<FormField>();
    public DbSet<TicketFieldValue> TicketFieldValues => Set<TicketFieldValue>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<TicketStatusLog> TicketStatusLogs => Set<TicketStatusLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Settings> Settings => Set<Settings>();
    public DbSet<TicketTypeSla> TicketTypeSlas => Set<TicketTypeSla>();
    public DbSet<FormFieldCondition> FormFieldConditions => Set<FormFieldCondition>();
    public DbSet<TicketEscalation> TicketEscalations => Set<TicketEscalation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
