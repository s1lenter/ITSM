using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ItsmModelConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasColumnName("asset_code").HasMaxLength(100).IsRequired();
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.Code).IsUnique();
        b.HasOne(x => x.AssetClass).WithMany(x => x.Assets)
            .HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Stage).WithMany(x => x.Assets)
            .HasForeignKey(x => x.StageId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany(x => x.Assets)
            .HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Place).WithMany(x => x.Assets)
            .HasForeignKey(x => x.PlaceId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Department).WithMany(x => x.Assets)
            .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.HolderUser).WithMany(x => x.Assets)
            .HasForeignKey(x => x.HolderUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class AssetRelationsConfiguration : IEntityTypeConfiguration<AssetAttribute>
{
    public void Configure(EntityTypeBuilder<AssetAttribute> b)
    {
        b.HasOne(x => x.Class).WithMany(x => x.AssetAttributes)
            .HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Reference).WithMany(x => x.AssetAttributes)
            .HasForeignKey(x => x.ReferenceId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class AssetAttributeValueConfiguration : IEntityTypeConfiguration<AssetAttributeValue>
{
    public void Configure(EntityTypeBuilder<AssetAttributeValue> b)
    {
        b.HasOne(x => x.Asset).WithMany(x => x.AssetAttributeValues)
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Attribute).WithMany(x => x.AttributeValues)
            .HasForeignKey(x => x.AttributeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ReferenceValueConfiguration : IEntityTypeConfiguration<ReferenceValue>
{
    public void Configure(EntityTypeBuilder<ReferenceValue> b)
    {
        b.HasOne(x => x.Reference).WithMany(x => x.Values)
            .HasForeignKey(x => x.ReferenceId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class AssetMovementConfiguration : IEntityTypeConfiguration<AssetMovement>
{
    public void Configure(EntityTypeBuilder<AssetMovement> b)
    {
        b.HasOne(x => x.Asset).WithMany(x => x.AssetMovements)
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.MoveType).WithMany(x => x.AssetMovements)
            .HasForeignKey(x => x.MoveTypeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Performer).WithMany()
            .HasForeignKey(x => x.PerformedById).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.FromUser).WithMany()
            .HasForeignKey(x => x.FromUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ToUser).WithMany()
            .HasForeignKey(x => x.ToUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.FromValue).WithMany(x => x.MovementsFrom)
            .HasForeignKey(x => x.FromValueId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ToValue).WithMany(x => x.MovementsTo)
            .HasForeignKey(x => x.ToValueId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class AssetHistoryConfiguration : IEntityTypeConfiguration<AssetHistory>
{
    public void Configure(EntityTypeBuilder<AssetHistory> b)
    {
        b.HasOne(x => x.Asset).WithMany(x => x.AssetHistories)
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.EventType).WithMany(x => x.AssetHistory)
            .HasForeignKey(x => x.EventTypeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Actor).WithMany(x => x.AssetHistories)
            .HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Movement).WithMany(x => x.AssetHistory)
            .HasForeignKey(x => x.MovementId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Ticket).WithMany()
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> b)
    {
        b.HasIndex(x => x.Number).IsUnique();
        b.HasOne(x => x.Type).WithMany(x => x.Tickets)
            .HasForeignKey(x => x.TypeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Author).WithMany(x => x.AuthoredTickets)
            .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Assignee).WithMany(x => x.AssignedTickets)
            .HasForeignKey(x => x.AssigneeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Status).WithMany(x => x.Tickets)
            .HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Criticality).WithMany(x => x.Tickets)
            .HasForeignKey(x => x.CriticalityId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Asset).WithMany(x => x.Tickets)
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TicketWorkflowConfiguration : IEntityTypeConfiguration<TicketStatusTransition>
{
    public void Configure(EntityTypeBuilder<TicketStatusTransition> b)
    {
        b.HasOne(x => x.FromStatus).WithMany(x => x.TransitionsFrom)
            .HasForeignKey(x => x.FromStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ToStatus).WithMany(x => x.TransitionsTo)
            .HasForeignKey(x => x.ToStatusId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TicketStatusLogConfiguration : IEntityTypeConfiguration<TicketStatusLog>
{
    public void Configure(EntityTypeBuilder<TicketStatusLog> b)
    {
        b.HasOne(x => x.Ticket).WithMany(x => x.StatusLogs)
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.FromStatus).WithMany(x => x.LogsFrom)
            .HasForeignKey(x => x.FromStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ToStatus).WithMany(x => x.LogsTo)
            .HasForeignKey(x => x.ToStatusId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.ChangedBy).WithMany()
            .HasForeignKey(x => x.ChangedById).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FormFieldConfiguration : IEntityTypeConfiguration<FormField>
{
    public void Configure(EntityTypeBuilder<FormField> b)
    {
        b.HasOne(x => x.Type).WithMany(x => x.FormFields)
            .HasForeignKey(x => x.TypeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.RefBook).WithMany(x => x.FormFields)
            .HasForeignKey(x => x.RefBookId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.TypeId, x.StartOrder });
    }
}

public sealed class TicketFieldValueConfiguration : IEntityTypeConfiguration<TicketFieldValue>
{
    public void Configure(EntityTypeBuilder<TicketFieldValue> b)
    {
        b.HasOne(x => x.Ticket).WithMany(x => x.FieldValues)
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Field).WithMany(x => x.Values)
            .HasForeignKey(x => x.FieldId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class TicketMessageConfiguration : IEntityTypeConfiguration<TicketMessage>
{
    public void Configure(EntityTypeBuilder<TicketMessage> b)
    {
        b.HasOne(x => x.Ticket).WithMany(x => x.Messages)
            .HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.User).WithMany(x => x.Messages)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> b)
    {
        b.HasOne(x => x.Message).WithMany(x => x.Attachments)
            .HasForeignKey(x => x.MessageId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.FieldValue).WithMany(x => x.Attachments)
            .HasForeignKey(x => x.FieldValueId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class MiscRelationsConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class TicketTypeSlaConfiguration : IEntityTypeConfiguration<TicketTypeSla>
{
    public void Configure(EntityTypeBuilder<TicketTypeSla> b)
    {
        b.HasIndex(x => new { x.TypeId, x.CriticalityId }).IsUnique();
        b.HasOne(x => x.Type).WithMany(x => x.SlaSettings).HasForeignKey(x => x.TypeId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Criticality).WithMany(x => x.SlaSettings).HasForeignKey(x => x.CriticalityId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FormFieldConditionConfiguration : IEntityTypeConfiguration<FormFieldCondition>
{
    public void Configure(EntityTypeBuilder<FormFieldCondition> b)
    {
        b.HasOne(x => x.Field).WithMany(x => x.Conditions).HasForeignKey(x => x.FieldId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.DependsOnField).WithMany().HasForeignKey(x => x.DependsOnFieldId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.FieldId, x.DependsOnFieldId }).IsUnique();
    }
}

public sealed class TicketEscalationConfiguration : IEntityTypeConfiguration<TicketEscalation>
{
    public void Configure(EntityTypeBuilder<TicketEscalation> b)
    {
        b.HasOne(x => x.Ticket).WithMany(x => x.Escalations).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.InitiatedBy).WithMany(x => x.InitiatedEscalations).HasForeignKey(x => x.InitiatedById).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PreviousCriticality).WithMany(x => x.EscalationsFrom).HasForeignKey(x => x.PreviousCriticalityId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.NewCriticality).WithMany(x => x.EscalationsTo).HasForeignKey(x => x.NewCriticalityId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SettingsConfiguration : IEntityTypeConfiguration<Settings>
{
    public void Configure(EntityTypeBuilder<Settings> b)
    {
        b.HasOne(x => x.ManualAssignee).WithMany()
            .HasForeignKey(x => x.ManualAssigneeId).OnDelete(DeleteBehavior.Restrict);
    }
}
