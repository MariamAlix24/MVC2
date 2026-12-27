namespace MVC2.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using MVC2.Entities;


    public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(M => M.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
            builder.HasOne(M => M.Member)
                   .WithMany(P => P.Memberships)
                   .HasForeignKey(M => M.MemberId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}