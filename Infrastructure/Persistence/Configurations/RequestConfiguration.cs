using BrilliantSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrilliantSystem.Infrastructure.Persistence.Configurations
{
    public class RequestConfiguration : IEntityTypeConfiguration<Request>
    {
        public void Configure(EntityTypeBuilder<Request> builder)
        {
            builder.ToTable("Requests");

            builder.HasOne(r => r.WorkflowInstance)
                .WithOne(w => w.Request)
                .HasForeignKey<WorkflowInstance>(w => w.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.RequestedBy)
                .WithMany()
                .HasForeignKey(r => r.RequestedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class WorkflowInstanceConfiguration : IEntityTypeConfiguration<WorkflowInstance>
    {
        public void Configure(EntityTypeBuilder<WorkflowInstance> builder)
        {
            builder.ToTable("WorkflowInstances");
        }
    }

    public class WorkflowInstanceStepConfiguration : IEntityTypeConfiguration<WorkflowInstanceStep>
    {
        public void Configure(EntityTypeBuilder<WorkflowInstanceStep> builder)
        {
            builder.ToTable("WorkflowInstanceSteps");

            builder.HasOne(s => s.WorkflowInstance)
                .WithMany(w => w.Steps)
                .HasForeignKey(s => s.WorkflowInstanceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.WorkflowStep)
                .WithMany()
                .HasForeignKey(s => s.WorkflowStepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.ActionedUser)
                .WithMany()
                .HasForeignKey(s => s.ActionedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.AssignedUser)
                .WithMany()
                .HasForeignKey(s => s.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}