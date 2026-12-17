using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Domain.Entities.Reporting;

namespace PMS.Persistence.ModelConfigurations
{
    internal class ReportResultTriumvirateTangoOfTelephonyConfiguration : IEntityTypeConfiguration<ReportResultTriumvirateTangoOfTelephony>
    {
        public void Configure(EntityTypeBuilder<ReportResultTriumvirateTangoOfTelephony> builder)
        {
            builder.HasNoKey();
        }
    }

    internal class ReportResultDailyProductivityandTimeAllocationMatrixConfiguration : IEntityTypeConfiguration<ReportResultDailyProductivityandTimeAllocationMatrix>
    {
        public void Configure(EntityTypeBuilder<ReportResultDailyProductivityandTimeAllocationMatrix> builder)
        {
            builder.HasNoKey();
        }
    }

    internal class ReportResultDailyOutboundSalesConfiguration : IEntityTypeConfiguration<ReportResultDailyOutboundSales>
    {
        public void Configure(EntityTypeBuilder<ReportResultDailyOutboundSales> builder)
        {
            builder.HasNoKey();
        }
    }

    internal class ReportResultOutboundSalesSummaryConfiguration : IEntityTypeConfiguration<ReportResultOutboundSalesSummary>
    {
        public void Configure(EntityTypeBuilder<ReportResultOutboundSalesSummary> builder)
        {
            builder.HasNoKey();
        }
    }

    internal class ReportResultClientTransferActivityConfiguration : IEntityTypeConfiguration<ReportResultClientTransferActivity>
    {
        public void Configure(EntityTypeBuilder<ReportResultClientTransferActivity> builder)
        {
            builder.HasNoKey();
        }
    }

    internal class ReportResultClientWisePerformanceConfiguration : IEntityTypeConfiguration<ReportResultClientWisePerformance>
    {
        public void Configure(EntityTypeBuilder<ReportResultClientWisePerformance> builder)
        {
            builder.HasNoKey();
            builder.Property(x => x.Week1)
                .HasPrecision(18, 2);
            builder.Property(x => x.Week2)
                .HasPrecision(18, 2);
            builder.Property(x => x.Week3)
                .HasPrecision(18, 2);
            builder.Property(x => x.Week4)
                .HasPrecision(18, 2);
            builder.Property(x => x.Week5)
                .HasPrecision(18, 2);
            builder.Property(x => x.Average)
               .HasPrecision(18, 2);
        }
    }
}
