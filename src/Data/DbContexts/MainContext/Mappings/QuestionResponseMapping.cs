using Core.Data;
using Data.DbContexts.MainContext.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.DbContexts.MainContext.Mappings;

public class QuestionResponseMapping : EntityMap<QuestionResponse>
{
    public override void Configure(EntityTypeBuilder<QuestionResponse> builder)
    {
        base.Configure(builder);

        builder.ToTable("QuestionResponses");

        builder.HasIndex(e => e.Question)
            .IsUnique();

        builder.Property(e => e.Question)
            .IsRequired();

        builder.Property(e => e.Response)
            .IsRequired();
    }
}