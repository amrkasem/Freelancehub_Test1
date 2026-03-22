// ============================================================
// FreelanceHub — EF Core Entity Configurations (IEntityTypeConfiguration)
// Version  : v5.2
// Pattern  : كل Entity له Configuration class منفصل
// Namespace: FreelanceHub.Infrastructure.Persistence.Configurations
// ============================================================
//
// 📁 LOGICAL STRUCTURE:
//   [1]  Identity      → AppUserConfiguration
//   [2]  Profiles      → FreelancerProfileConfiguration, ClientProfileConfiguration
//   [3]  Skills        → FreelancerSkillConfiguration, PortfolioItemConfiguration,
//                        PortfolioAttachmentConfiguration, SkillTestResultConfiguration
//                        FreelancerExperienceConfiguration, FreelancerCertificationConfiguration
//   [4]  Gigs          → GigServiceConfiguration, GigPackageConfiguration,
//                        GigAddonConfiguration, GigImageConfiguration,
//                        GigTagConfiguration, GigFaqConfiguration
//   [5]  Projects      → ProjectConfiguration, ProjectSkillConfiguration,
//                        ProjectAttachmentConfiguration, ProposalConfiguration,
//                        ProposalAttachmentConfiguration, CounterOfferConfiguration
//   [6]  Contracts     → ContractConfiguration, MilestoneConfiguration,
//                        ContractEscrowConfiguration, MilestoneEscrowConfiguration
//   [7]  Orders        → OrderConfiguration, OrderAddonConfiguration,
//                        OrderEscrowConfiguration, OrderDeliveryConfiguration,
//                        MilestoneDeliveryConfiguration, OrderDeliveryFileConfiguration,
//                        MilestoneDeliveryFileConfiguration
//   [8]  Financial     → WalletConfiguration, WalletTransactionConfiguration,
//                        ConnectBalanceConfiguration, ConnectTransactionConfiguration,
//                        ConnectPurchaseConfiguration, SubscriptionConfiguration,
//                        OrderInvoiceConfiguration, ContractInvoiceConfiguration,
//                        SubscriptionInvoiceConfiguration, ConnectPurchaseInvoiceConfiguration
//   [9]  Communication → MessageThreadConfiguration, MessageConfiguration,
//                        MessageAttachmentConfiguration, MessageReactionConfiguration,
//                        NotificationConfiguration, NotificationSettingConfiguration
//   [10] Reviews       → ContractReviewConfiguration, OrderReviewConfiguration
//   [11] Disputes      → ContractDisputeConfiguration, OrderDisputeConfiguration,
//                        MilestoneDisputeConfiguration, ContractDisputeEvidenceConfiguration,
//                        OrderDisputeEvidenceConfiguration, MilestoneDisputeEvidenceConfiguration
//   [12] Reports       → ReportConfiguration
//   [13] Search        → SearchRankingWeightConfiguration,
//                        FreelancerProfileRankingLogConfiguration,
//                        GigServiceRankingLogConfiguration,
//                        FreelancerProfileFraudAlertConfiguration,
//                        GigServiceFraudAlertConfiguration
//   [14] Admin         → CategoryConfiguration, SkillTestConfiguration,
//                        IdentityVerificationConfiguration, ContentReviewQueueConfiguration,
//                        CommissionRuleConfiguration, SystemConnectSettingConfiguration,
//                        PlatformSettingConfiguration, AuditLogConfiguration
// ============================================================

using FreelanceHub.Domain.Common;
using FreelanceHub.Domain.Entities;
using FreelanceHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceHub.Infrastructure.Persistence.Configurations
{
    // ════════════════════════════════════════════════════════════
    // [1] IDENTITY
    // ════════════════════════════════════════════════════════════

    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(u => u.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(u => u.ProfilePhotoUrl)
                   .HasMaxLength(500);

            builder.Property(u => u.Role)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(u => u.PaypalPayerId)
                   .HasMaxLength(100);

            builder.Property(u => u.CreatedAt)
                   .IsRequired();
        }
    }


    // ════════════════════════════════════════════════════════════
    // [2] PROFILES
    // ════════════════════════════════════════════════════════════

    public class FreelancerProfileConfiguration : IEntityTypeConfiguration<FreelancerProfile>
    {
        public void Configure(EntityTypeBuilder<FreelancerProfile> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            // ⚠️ string FK intentional — ترفع لـ IdentityUser.Id
            builder.HasOne(fp => fp.User)
                   .WithOne(u => u.FreelancerProfile)
                   .HasForeignKey<FreelancerProfile>(fp => fp.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ─── Properties ──────────────────────────────────
            builder.Property(fp => fp.UserId).IsRequired().HasMaxLength(450);

            builder.Property(fp => fp.Title)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(fp => fp.Bio).HasMaxLength(2000);

            builder.Property(fp => fp.HourlyRate)
                   .HasColumnType("decimal(10,2)");

            builder.Property(fp => fp.Level)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(fp => fp.AvgRating)
                   .HasColumnType("decimal(3,2)");

            builder.Property(fp => fp.CompletionRate)
                   .HasColumnType("decimal(5,2)");

            builder.Property(fp => fp.ResponseTimeHrs)
                   .HasColumnType("decimal(6,2)");

            builder.Property(fp => fp.TotalEarnings)
                   .HasColumnType("decimal(18,2)");

            builder.Property(fp => fp.ProfileSlug).HasMaxLength(100);
            builder.Property(fp => fp.LinkedInUrl).HasMaxLength(300);
            builder.Property(fp => fp.GitHubUrl).HasMaxLength(300);
            builder.Property(fp => fp.SuspendReason).HasMaxLength(500);

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(fp => fp.UserId)
                   .IsUnique()
                   .HasDatabaseName("UX_FreelancerProfile_UserId");

            builder.HasIndex(fp => fp.ProfileSlug)
                   .IsUnique()
                   .HasDatabaseName("UX_FreelancerProfile_Slug");

            builder.HasIndex(fp => fp.SearchScore)
                   .HasDatabaseName("IX_FreelancerProfile_SearchScore");

            builder.HasIndex(fp => fp.Level)
                   .HasDatabaseName("IX_FreelancerProfile_Level");
        }
    }

    public class ClientProfileConfiguration : IEntityTypeConfiguration<ClientProfile>
    {
        public void Configure(EntityTypeBuilder<ClientProfile> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(cp => cp.User)
                   .WithOne(u => u.ClientProfile)
                   .HasForeignKey<ClientProfile>(cp => cp.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ─── Properties ──────────────────────────────────
            builder.Property(cp => cp.UserId).IsRequired().HasMaxLength(450);
            builder.Property(cp => cp.CompanyName).HasMaxLength(200);
            builder.Property(cp => cp.Website).HasMaxLength(300);
            builder.Property(cp => cp.Description).HasMaxLength(1000);
            builder.Property(cp => cp.Country).HasMaxLength(100);

            builder.Property(cp => cp.TotalSpent)
                   .HasColumnType("decimal(18,2)");

            builder.Property(cp => cp.AvgRating)
                   .HasColumnType("decimal(3,2)");

            builder.Property(cp => cp.SuspendReason).HasMaxLength(500);

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(cp => cp.UserId)
                   .IsUnique()
                   .HasDatabaseName("UX_ClientProfile_UserId");
        }
    }


    // ════════════════════════════════════════════════════════════
    // [3] SKILLS & PORTFOLIO
    // ════════════════════════════════════════════════════════════

    public class FreelancerExperienceConfiguration : IEntityTypeConfiguration<FreelancerExperience>
    {
        public void Configure(EntityTypeBuilder<FreelancerExperience> builder)
        {
            builder.HasOne(fe => fe.FreelancerProfile)
                   .WithMany(fp => fp.Experiences)
                   .HasForeignKey(fe => fe.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(fe => fe.JobTitle).IsRequired().HasMaxLength(150);
            builder.Property(fe => fe.Company).IsRequired().HasMaxLength(150);
            builder.Property(fe => fe.Description).HasMaxLength(1000);
        }
    }

    public class FreelancerCertificationConfiguration : IEntityTypeConfiguration<FreelancerCertification>
    {
        public void Configure(EntityTypeBuilder<FreelancerCertification> builder)
        {
            builder.HasOne(fc => fc.FreelancerProfile)
                   .WithMany(fp => fp.Certifications)
                   .HasForeignKey(fc => fc.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(fc => fc.Name).IsRequired().HasMaxLength(200);
            builder.Property(fc => fc.Institution).IsRequired().HasMaxLength(200);
            builder.Property(fc => fc.FileUrl).HasMaxLength(500);
        }
    }

    public class FreelancerSkillConfiguration : IEntityTypeConfiguration<FreelancerSkill>
    {
        public void Configure(EntityTypeBuilder<FreelancerSkill> builder)
        {
            builder.HasOne(fs => fs.FreelancerProfile)
                   .WithMany(fp => fp.Skills)
                   .HasForeignKey(fs => fs.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(fs => fs.SkillName).IsRequired().HasMaxLength(100);

            builder.Property(fs => fs.SkillLevel)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasIndex(fs => new { fs.FreelancerProfileId, fs.SkillName })
                   .IsUnique()
                   .HasDatabaseName("UX_FreelancerSkill_ProfileSkill");
        }
    }

    public class PortfolioItemConfiguration : IEntityTypeConfiguration<PortfolioItem>
    {
        public void Configure(EntityTypeBuilder<PortfolioItem> builder)
        {
            builder.HasOne(pi => pi.FreelancerProfile)
                   .WithMany(fp => fp.PortfolioItems)
                   .HasForeignKey(pi => pi.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(pi => pi.Title).IsRequired().HasMaxLength(200);
            builder.Property(pi => pi.Description).HasMaxLength(1000);
            builder.Property(pi => pi.ExternalUrl).HasMaxLength(500);
        }
    }

    public class PortfolioAttachmentConfiguration : IEntityTypeConfiguration<PortfolioAttachment>
    {
        public void Configure(EntityTypeBuilder<PortfolioAttachment> builder)
        {
            builder.HasOne(pa => pa.PortfolioItem)
                   .WithMany(pi => pi.Attachments)
                   .HasForeignKey(pa => pa.PortfolioItemId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(pa => pa.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(pa => pa.FileName).IsRequired().HasMaxLength(255);
            builder.Property(pa => pa.FileType).IsRequired().HasMaxLength(100);
        }
    }

    public class SkillTestResultConfiguration : IEntityTypeConfiguration<SkillTestResult>
    {
        public void Configure(EntityTypeBuilder<SkillTestResult> builder)
        {
            builder.HasOne(str => str.FreelancerProfile)
                   .WithMany(fp => fp.SkillTestResults)
                   .HasForeignKey(str => str.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(str => str.SkillTest)
                   .WithMany(st => st.Results)
                   .HasForeignKey(str => str.TestId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // مستقل يعيد الاختبار مرة واحدة فقط
            builder.HasIndex(str => new { str.FreelancerProfileId, str.TestId })
                   .IsUnique()
                   .HasDatabaseName("UX_SkillTestResult_FreelancerTest");
        }
    }


    // ════════════════════════════════════════════════════════════
    // [4] GIGS
    // ════════════════════════════════════════════════════════════

    public class GigServiceConfiguration : IEntityTypeConfiguration<GigService>
    {
        public void Configure(EntityTypeBuilder<GigService> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(gs => gs.FreelancerProfile)
                   .WithMany(fp => fp.GigServices)
                   .HasForeignKey(gs => gs.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(gs => gs.Category)
                   .WithMany(c => c.GigServices)
                   .HasForeignKey(gs => gs.CategoryId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ─── Properties ──────────────────────────────────
            builder.Property(gs => gs.Title).IsRequired().HasMaxLength(200);
            builder.Property(gs => gs.Description).IsRequired().HasMaxLength(5000);

            builder.Property(gs => gs.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(gs => gs.PreviewVideoUrl).HasMaxLength(500);
            builder.Property(gs => gs.AdminReviewNote).HasMaxLength(1000);

            builder.Property(gs => gs.AvgRating)
                   .HasColumnType("decimal(3,2)");

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(gs => new { gs.FreelancerProfileId, gs.Status })
                   .HasDatabaseName("IX_GigService_FreelancerStatus");

            builder.HasIndex(gs => gs.SearchScore)
                   .HasDatabaseName("IX_GigService_SearchScore");

            builder.HasIndex(gs => gs.CategoryId)
                   .HasDatabaseName("IX_GigService_Category");
        }
    }

    public class GigPackageConfiguration : IEntityTypeConfiguration<GigPackage>
    {
        public void Configure(EntityTypeBuilder<GigPackage> builder)
        {
            builder.HasOne(gp => gp.GigService)
                   .WithMany(gs => gs.Packages)
                   .HasForeignKey(gp => gp.GigId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(gp => gp.Level)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(gp => gp.Title).IsRequired().HasMaxLength(100);
            builder.Property(gp => gp.Description).IsRequired().HasMaxLength(500);

            builder.Property(gp => gp.Price)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            // كل Gig له باقة واحدة فقط لكل مستوى
            builder.HasIndex(gp => new { gp.GigId, gp.Level })
                   .IsUnique()
                   .HasDatabaseName("UX_GigPackage_GigLevel");
        }
    }

    public class GigAddonConfiguration : IEntityTypeConfiguration<GigAddon>
    {
        public void Configure(EntityTypeBuilder<GigAddon> builder)
        {
            builder.HasOne(ga => ga.GigService)
                   .WithMany(gs => gs.Addons)
                   .HasForeignKey(ga => ga.GigId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(ga => ga.Title).IsRequired().HasMaxLength(150);
            builder.Property(ga => ga.Description).HasMaxLength(500);

            builder.Property(ga => ga.Price)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");
        }
    }

    public class GigImageConfiguration : IEntityTypeConfiguration<GigImage>
    {
        public void Configure(EntityTypeBuilder<GigImage> builder)
        {
            builder.HasOne(gi => gi.GigService)
                   .WithMany(gs => gs.Images)
                   .HasForeignKey(gi => gi.GigId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(gi => gi.ImageUrl).IsRequired().HasMaxLength(500);
        }
    }

    public class GigTagConfiguration : IEntityTypeConfiguration<GigTag>
    {
        public void Configure(EntityTypeBuilder<GigTag> builder)
        {
            builder.HasOne(gt => gt.GigService)
                   .WithMany(gs => gs.Tags)
                   .HasForeignKey(gt => gt.GigId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(gt => gt.TagName).IsRequired().HasMaxLength(50);

            builder.HasIndex(gt => new { gt.GigId, gt.TagName })
                   .IsUnique()
                   .HasDatabaseName("UX_GigTag_GigTagName");
        }
    }

    public class GigFaqConfiguration : IEntityTypeConfiguration<GigFaq>
    {
        public void Configure(EntityTypeBuilder<GigFaq> builder)
        {
            builder.HasOne(gf => gf.GigService)
                   .WithMany(gs => gs.FAQs)
                   .HasForeignKey(gf => gf.GigId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(gf => gf.Question).IsRequired().HasMaxLength(300);
            builder.Property(gf => gf.Answer).IsRequired().HasMaxLength(1000);
        }
    }


    // ════════════════════════════════════════════════════════════
    // [5] PROJECTS
    // ════════════════════════════════════════════════════════════

    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(p => p.ClientProfile)
                   .WithMany(cp => cp.Projects)
                   .HasForeignKey(p => p.ClientProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Projects)
                   .HasForeignKey(p => p.CategoryId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ─── Properties ──────────────────────────────────
            builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(5000);

            builder.Property(p => p.BudgetMin).HasColumnType("decimal(10,2)");
            builder.Property(p => p.BudgetMax).HasColumnType("decimal(10,2)");
            builder.Property(p => p.BudgetFixed).HasColumnType("decimal(10,2)");

            builder.Property(p => p.Type)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(p => p.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(p => p.Visibility)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(p => p.ExpectedDuration)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(p => p.AdminReviewNote).HasMaxLength(1000);

            // v5.2: رسوم نشر المشروع
            builder.Property(p => p.PostingFeeAmount)
                   .HasColumnType("decimal(10,2)");

            builder.Property(p => p.PostingFeeStatus)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(p => new { p.ClientProfileId, p.Status })
                   .HasDatabaseName("IX_Project_ClientStatus");

            builder.HasIndex(p => new { p.CategoryId, p.Status })
                   .HasDatabaseName("IX_Project_CategoryStatus");
        }
    }

    public class ProjectSkillConfiguration : IEntityTypeConfiguration<ProjectSkill>
    {
        public void Configure(EntityTypeBuilder<ProjectSkill> builder)
        {
            builder.HasOne(ps => ps.Project)
                   .WithMany(p => p.Skills)
                   .HasForeignKey(ps => ps.ProjectId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(ps => ps.SkillName).IsRequired().HasMaxLength(100);

            builder.HasIndex(ps => new { ps.ProjectId, ps.SkillName })
                   .IsUnique()
                   .HasDatabaseName("UX_ProjectSkill_ProjectSkillName");
        }
    }

    public class ProjectAttachmentConfiguration : IEntityTypeConfiguration<ProjectAttachment>
    {
        public void Configure(EntityTypeBuilder<ProjectAttachment> builder)
        {
            builder.HasOne(pa => pa.Project)
                   .WithMany(p => p.Attachments)
                   .HasForeignKey(pa => pa.ProjectId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(pa => pa.FileName).IsRequired().HasMaxLength(255);
            builder.Property(pa => pa.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(pa => pa.FileType).IsRequired().HasMaxLength(100);
        }
    }

    public class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
    {
        public void Configure(EntityTypeBuilder<Proposal> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(pr => pr.Project)
                   .WithMany(p => p.Proposals)
                   .HasForeignKey(pr => pr.ProjectId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pr => pr.FreelancerProfile)
                   .WithMany(fp => fp.Proposals)
                   .HasForeignKey(pr => pr.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ─── Properties ──────────────────────────────────
            builder.Property(pr => pr.Price)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            builder.Property(pr => pr.CoverLetter).IsRequired().HasMaxLength(3000);

            builder.Property(pr => pr.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // مستقل يقدم عرض واحد فقط لكل مشروع
            builder.HasIndex(pr => new { pr.ProjectId, pr.FreelancerProfileId })
                   .IsUnique()
                   .HasDatabaseName("UX_Proposal_ProjectFreelancer");
        }
    }

    public class ProposalAttachmentConfiguration : IEntityTypeConfiguration<ProposalAttachment>
    {
        public void Configure(EntityTypeBuilder<ProposalAttachment> builder)
        {
            builder.HasOne(pa => pa.Proposal)
                   .WithMany(p => p.Attachments)
                   .HasForeignKey(pa => pa.ProposalId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(pa => pa.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(pa => pa.FileName).IsRequired().HasMaxLength(255);
        }
    }

    public class CounterOfferConfiguration : IEntityTypeConfiguration<CounterOffer>
    {
        public void Configure(EntityTypeBuilder<CounterOffer> builder)
        {
            builder.HasOne(co => co.Proposal)
                   .WithMany(p => p.CounterOffers)
                   .HasForeignKey(co => co.ProposalId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(co => co.SenderRole)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(co => co.Price)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            builder.Property(co => co.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(co => co.Message).HasMaxLength(1000);
        }
    }


    // ════════════════════════════════════════════════════════════
    // [6] CONTRACTS & MILESTONES
    // ════════════════════════════════════════════════════════════

    public class ContractConfiguration : IEntityTypeConfiguration<Contract>
    {
        public void Configure(EntityTypeBuilder<Contract> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(c => c.ClientProfile)
                   .WithMany(cp => cp.Contracts)
                   .HasForeignKey(c => c.ClientProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.FreelancerProfile)
                   .WithMany(fp => fp.Contracts)
                   .HasForeignKey(c => c.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // nullable — Contract قد يكون بدون Project أو Proposal
            builder.HasOne(c => c.Project)
                   .WithMany(p => p.Contracts)
                   .HasForeignKey(c => c.ProjectId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(c => c.Proposal)
                   .WithOne(p => p.Contract)
                   .HasForeignKey<Contract>(c => c.ProposalId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            // ─── Properties ──────────────────────────────────
            builder.Property(c => c.Terms).IsRequired().HasMaxLength(5000);

            builder.Property(c => c.TotalAmount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(c => c.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(c => new { c.ClientProfileId, c.Status })
                   .HasDatabaseName("IX_Contract_ClientStatus");

            builder.HasIndex(c => new { c.FreelancerProfileId, c.Status })
                   .HasDatabaseName("IX_Contract_FreelancerStatus");
        }
    }

    public class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
    {
        public void Configure(EntityTypeBuilder<Milestone> builder)
        {
            builder.HasOne(m => m.Contract)
                   .WithMany(c => c.Milestones)
                   .HasForeignKey(m => m.ContractId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(m => m.Title).IsRequired().HasMaxLength(200);

            builder.Property(m => m.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(m => m.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasIndex(m => new { m.ContractId, m.Status })
                   .HasDatabaseName("IX_Milestone_ContractStatus");
        }
    }

    public class ContractEscrowConfiguration : IEntityTypeConfiguration<ContractEscrow>
    {
        public void Configure(EntityTypeBuilder<ContractEscrow> builder)
        {
            // ⚠️ مالي/حساس — Restrict دائماً
            builder.HasOne(ce => ce.Contract)
                   .WithOne(c => c.Escrow)
                   .HasForeignKey<ContractEscrow>(ce => ce.ContractId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(ce => ce.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(ce => ce.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(ce => ce.PaypalOrderId).HasMaxLength(200);
            builder.Property(ce => ce.PaypalCaptureId).HasMaxLength(200);

            // Optimistic concurrency ⚠️
            builder.Property(ce => ce.RowVersion).IsRowVersion();
        }
    }

    public class MilestoneEscrowConfiguration : IEntityTypeConfiguration<MilestoneEscrow>
    {
        public void Configure(EntityTypeBuilder<MilestoneEscrow> builder)
        {
            // ⚠️ مالي/حساس
            builder.HasOne(me => me.Milestone)
                   .WithOne(m => m.Escrow)
                   .HasForeignKey<MilestoneEscrow>(me => me.MilestoneId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(me => me.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(me => me.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(me => me.PaypalOrderId).HasMaxLength(200);
            builder.Property(me => me.PaypalCaptureId).HasMaxLength(200);

            // Optimistic concurrency ⚠️
            builder.Property(me => me.RowVersion).IsRowVersion();
        }
    }


    // ════════════════════════════════════════════════════════════
    // [7] ORDERS
    // ════════════════════════════════════════════════════════════

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(o => o.GigService)
                   .WithMany(gs => gs.Orders)
                   .HasForeignKey(o => o.GigServiceId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.ClientProfile)
                   .WithMany(cp => cp.Orders)
                   .HasForeignKey(o => o.ClientProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.FreelancerProfile)
                   .WithMany(fp => fp.Orders)
                   .HasForeignKey(o => o.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.Package)
                   .WithMany(gp => gp.Orders)
                   .HasForeignKey(o => o.GigPackageId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ─── Properties ──────────────────────────────────
            builder.Property(o => o.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(o => o.TotalAmount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(o => new { o.FreelancerProfileId, o.Status })
                   .HasDatabaseName("IX_Order_FreelancerStatus");

            builder.HasIndex(o => new { o.ClientProfileId, o.Status })
                   .HasDatabaseName("IX_Order_ClientStatus");

            // AutoApproveAt — Hangfire job يسكانه
            builder.HasIndex(o => o.AutoApproveAt)
                   .HasDatabaseName("IX_Order_AutoApproveAt");
        }
    }

    public class OrderAddonConfiguration : IEntityTypeConfiguration<OrderAddon>
    {
        public void Configure(EntityTypeBuilder<OrderAddon> builder)
        {
            builder.HasOne(oa => oa.Order)
                   .WithMany(o => o.Addons)
                   .HasForeignKey(oa => oa.OrderId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oa => oa.GigAddon)
                   .WithMany(ga => ga.OrderAddons)
                   .HasForeignKey(oa => oa.GigAddonId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(oa => oa.PriceAtOrder)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");
        }
    }

    public class OrderEscrowConfiguration : IEntityTypeConfiguration<OrderEscrow>
    {
        public void Configure(EntityTypeBuilder<OrderEscrow> builder)
        {
            // ⚠️ مالي/حساس
            builder.HasOne(oe => oe.Order)
                   .WithOne(o => o.Escrow)
                   .HasForeignKey<OrderEscrow>(oe => oe.OrderId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(oe => oe.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(oe => oe.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(oe => oe.PaypalOrderId).HasMaxLength(200);
            builder.Property(oe => oe.PaypalCaptureId).HasMaxLength(200);

            // Optimistic concurrency ⚠️
            builder.Property(oe => oe.RowVersion).IsRowVersion();
        }
    }

    public class OrderDeliveryConfiguration : IEntityTypeConfiguration<OrderDelivery>
    {
        public void Configure(EntityTypeBuilder<OrderDelivery> builder)
        {
            builder.HasOne(od => od.Order)
                   .WithMany(o => o.Deliveries)
                   .HasForeignKey(od => od.OrderId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(od => od.FreelancerProfile)
                   .WithMany(fp => fp.OrderDeliveries)
                   .HasForeignKey(od => od.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(od => od.Note).HasMaxLength(2000);
        }
    }

    public class MilestoneDeliveryConfiguration : IEntityTypeConfiguration<MilestoneDelivery>
    {
        public void Configure(EntityTypeBuilder<MilestoneDelivery> builder)
        {
            builder.HasOne(md => md.Milestone)
                   .WithMany(m => m.Deliveries)
                   .HasForeignKey(md => md.MilestoneId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(md => md.FreelancerProfile)
                   .WithMany(fp => fp.MilestoneDeliveries)
                   .HasForeignKey(md => md.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(md => md.Note).HasMaxLength(2000);
        }
    }

    public class OrderDeliveryFileConfiguration : IEntityTypeConfiguration<OrderDeliveryFile>
    {
        public void Configure(EntityTypeBuilder<OrderDeliveryFile> builder)
        {
            // ✅ v5.2: FK إجباري NOT NULL — بدل nullable polymorphic
            builder.HasOne(f => f.OrderDelivery)
                   .WithMany(od => od.Files)
                   .HasForeignKey(f => f.OrderDeliveryId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(f => f.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(f => f.FileName).IsRequired().HasMaxLength(255);
            builder.Property(f => f.FileType).IsRequired().HasMaxLength(100);
        }
    }

    public class MilestoneDeliveryFileConfiguration : IEntityTypeConfiguration<MilestoneDeliveryFile>
    {
        public void Configure(EntityTypeBuilder<MilestoneDeliveryFile> builder)
        {
            // ✅ v5.2: FK إجباري NOT NULL — بدل nullable polymorphic
            builder.HasOne(f => f.MilestoneDelivery)
                   .WithMany(md => md.Files)
                   .HasForeignKey(f => f.MilestoneDeliveryId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(f => f.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(f => f.FileName).IsRequired().HasMaxLength(255);
            builder.Property(f => f.FileType).IsRequired().HasMaxLength(100);
        }
    }


    // ════════════════════════════════════════════════════════════
    // [8] FINANCIAL
    // ════════════════════════════════════════════════════════════

    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            // ⚠️ string FK intentional
            builder.HasOne(w => w.User)
                   .WithOne(u => u.Wallet)
                   .HasForeignKey<Wallet>(w => w.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(w => w.UserId).IsRequired().HasMaxLength(450);

            builder.Property(w => w.AvailableBalance)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(w => w.PendingBalance)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(w => w.WithdrawableBalance)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(w => w.Currency)
                   .IsRequired()
                   .HasMaxLength(10);

            // Optimistic concurrency ⚠️
            builder.Property(w => w.RowVersion).IsRowVersion();

            builder.HasIndex(w => w.UserId)
                   .IsUnique()
                   .HasDatabaseName("UX_Wallet_UserId");
        }
    }

    public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
    {
        public void Configure(EntityTypeBuilder<WalletTransaction> builder)
        {
            builder.HasOne(wt => wt.Wallet)
                   .WithMany(w => w.Transactions)
                   .HasForeignKey(wt => wt.WalletId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(wt => wt.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(wt => wt.Type)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(wt => wt.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(wt => wt.Reference).HasMaxLength(500);

            // v5.2: §6.1 — Hold 7 أيام — null للأنواع غير القابلة للسحب
            // Index لـ Hangfire job اللي بيفحص الحقل ده
            builder.HasIndex(wt => wt.AvailableForWithdrawalAt)
                   .HasDatabaseName("IX_WalletTransaction_AvailableForWithdrawal");

            builder.HasIndex(wt => new { wt.WalletId, wt.CreatedAt })
                   .HasDatabaseName("IX_WalletTransaction_WalletDate");
        }
    }

    public class ConnectBalanceConfiguration : IEntityTypeConfiguration<ConnectBalance>
    {
        public void Configure(EntityTypeBuilder<ConnectBalance> builder)
        {
            // ⚠️ string FK intentional
            builder.HasOne(cb => cb.User)
                   .WithOne(u => u.ConnectBalance)
                   .HasForeignKey<ConnectBalance>(cb => cb.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(cb => cb.UserId).IsRequired().HasMaxLength(450);

            // Optimistic concurrency ⚠️
            builder.Property(cb => cb.RowVersion).IsRowVersion();

            builder.HasIndex(cb => cb.UserId)
                   .IsUnique()
                   .HasDatabaseName("UX_ConnectBalance_UserId");
        }
    }

    public class ConnectTransactionConfiguration : IEntityTypeConfiguration<ConnectTransaction>
    {
        public void Configure(EntityTypeBuilder<ConnectTransaction> builder)
        {
            builder.HasOne(ct => ct.ConnectBalance)
                   .WithMany(cb => cb.Transactions)
                   .HasForeignKey(ct => ct.ConnectBalanceId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // nullable — بعض العمليات مش مرتبطة بـ Purchase (مثل MonthlyReset)
            builder.HasOne(ct => ct.ConnectPurchase)
                   .WithMany(cp => cp.Transactions)
                   .HasForeignKey(ct => ct.ConnectPurchaseId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(ct => ct.TransactionType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(ct => ct.ReferenceType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasIndex(ct => new { ct.ConnectBalanceId, ct.CreatedAt })
                   .HasDatabaseName("IX_ConnectTransaction_BalanceDate");
        }
    }

    public class ConnectPurchaseConfiguration : IEntityTypeConfiguration<ConnectPurchase>
    {
        public void Configure(EntityTypeBuilder<ConnectPurchase> builder)
        {
            // ⚠️ string FK intentional
            builder.HasOne(cp => cp.User)
                   .WithMany()
                   .HasForeignKey(cp => cp.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(cp => cp.UserId).IsRequired().HasMaxLength(450);

            builder.Property(cp => cp.AmountPaidUsd)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            builder.Property(cp => cp.PaypalOrderId).IsRequired().HasMaxLength(200);
        }
    }

    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            // ⚠️ string FK intentional
            builder.HasOne(s => s.User)
                   .WithMany(u => u.Subscriptions)
                   .HasForeignKey(s => s.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(s => s.UserId).IsRequired().HasMaxLength(450);

            builder.Property(s => s.Plan)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(s => s.PaypalSubscriptionId).HasMaxLength(200);

            builder.HasIndex(s => new { s.UserId, s.IsActive })
                   .HasDatabaseName("IX_Subscription_UserActive");
        }
    }

    public class OrderInvoiceConfiguration : IEntityTypeConfiguration<OrderInvoice>
    {
        public void Configure(EntityTypeBuilder<OrderInvoice> builder)
        {
            // ⚠️ مالي
            builder.HasOne(oi => oi.Order)
                   .WithOne(o => o.Invoice)
                   .HasForeignKey<OrderInvoice>(oi => oi.OrderId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(oi => oi.User)
                   .WithMany(u => u.OrderInvoices)
                   .HasForeignKey(oi => oi.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(oi => oi.UserId).IsRequired().HasMaxLength(450);

            builder.Property(oi => oi.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(oi => oi.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);
        }
    }

    public class ContractInvoiceConfiguration : IEntityTypeConfiguration<ContractInvoice>
    {
        public void Configure(EntityTypeBuilder<ContractInvoice> builder)
        {
            // ⚠️ مالي
            builder.HasOne(ci => ci.Contract)
                   .WithOne(c => c.Invoice)
                   .HasForeignKey<ContractInvoice>(ci => ci.ContractId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ci => ci.User)
                   .WithMany(u => u.ContractInvoices)
                   .HasForeignKey(ci => ci.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(ci => ci.UserId).IsRequired().HasMaxLength(450);

            builder.Property(ci => ci.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(ci => ci.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);
        }
    }

    public class SubscriptionInvoiceConfiguration : IEntityTypeConfiguration<SubscriptionInvoice>
    {
        public void Configure(EntityTypeBuilder<SubscriptionInvoice> builder)
        {
            // ⚠️ مالي
            builder.HasOne(si => si.Subscription)
                   .WithMany(s => s.Invoices)
                   .HasForeignKey(si => si.SubscriptionId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(si => si.User)
                   .WithMany(u => u.SubscriptionInvoices)
                   .HasForeignKey(si => si.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(si => si.UserId).IsRequired().HasMaxLength(450);

            builder.Property(si => si.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(si => si.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);
        }
    }

    public class ConnectPurchaseInvoiceConfiguration : IEntityTypeConfiguration<ConnectPurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<ConnectPurchaseInvoice> builder)
        {
            // ⚠️ مالي
            builder.HasOne(cpi => cpi.ConnectPurchase)
                   .WithOne(cp => cp.Invoice)
                   .HasForeignKey<ConnectPurchaseInvoice>(cpi => cpi.ConnectPurchaseId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cpi => cpi.User)
                   .WithMany(u => u.ConnectPurchaseInvoices)
                   .HasForeignKey(cpi => cpi.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(cpi => cpi.UserId).IsRequired().HasMaxLength(450);

            builder.Property(cpi => cpi.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(cpi => cpi.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);
        }
    }


    // ════════════════════════════════════════════════════════════
    // [9] COMMUNICATION
    // ════════════════════════════════════════════════════════════

    public class MessageThreadConfiguration : IEntityTypeConfiguration<MessageThread>
    {
        public void Configure(EntityTypeBuilder<MessageThread> builder)
        {
            // ─── FKs ─────────────────────────────────────────
            builder.HasOne(mt => mt.ClientProfile)
                   .WithMany(cp => cp.MessageThreads)
                   .HasForeignKey(mt => mt.ClientProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(mt => mt.FreelancerProfile)
                   .WithMany(fp => fp.MessageThreads)
                   .HasForeignKey(mt => mt.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // nullable — Thread ممكن يكون مرتبط بـ Project أو Order أو لا
            builder.HasOne(mt => mt.Project)
                   .WithMany(p => p.MessageThreads)
                   .HasForeignKey(mt => mt.ProjectId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(mt => mt.Order)
                   .WithMany(o => o.MessageThreads)
                   .HasForeignKey(mt => mt.OrderId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(mt => new { mt.ClientProfileId, mt.FreelancerProfileId })
                   .HasDatabaseName("IX_MessageThread_ClientFreelancer");
        }
    }

    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            // BaseEntityLong — BIGINT PK
            builder.HasOne(m => m.Thread)
                   .WithMany(mt => mt.Messages)
                   .HasForeignKey(m => m.ThreadId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ⚠️ string FK intentional — SenderUserId → IdentityUser.Id
            builder.HasOne(m => m.Sender)
                   .WithMany()
                   .HasForeignKey(m => m.SenderUserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // Self-reference — ReplyTo
            builder.HasOne(m => m.ReplyTo)
                   .WithMany()
                   .HasForeignKey(m => m.ReplyToId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(m => m.SenderUserId).IsRequired().HasMaxLength(450);
            builder.Property(m => m.Content).HasMaxLength(5000);
            builder.Property(m => m.MediaUrl).HasMaxLength(500);

            builder.Property(m => m.Type)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // ─── Indexes ─────────────────────────────────────
            builder.HasIndex(m => new { m.ThreadId, m.CreatedAt })
                   .HasDatabaseName("IX_Message_ThreadCreated");
        }
    }

    public class MessageAttachmentConfiguration : IEntityTypeConfiguration<MessageAttachment>
    {
        public void Configure(EntityTypeBuilder<MessageAttachment> builder)
        {
            // FK → BIGINT (Message.Id)
            builder.HasOne(ma => ma.Message)
                   .WithMany(m => m.Attachments)
                   .HasForeignKey(ma => ma.MessageId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(ma => ma.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(ma => ma.FileName).IsRequired().HasMaxLength(255);
            builder.Property(ma => ma.FileType).IsRequired().HasMaxLength(100);
        }
    }

    public class MessageReactionConfiguration : IEntityTypeConfiguration<MessageReaction>
    {
        public void Configure(EntityTypeBuilder<MessageReaction> builder)
        {
            // FK → BIGINT (Message.Id)
            builder.HasOne(mr => mr.Message)
                   .WithMany(m => m.Reactions)
                   .HasForeignKey(mr => mr.MessageId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(mr => mr.ReactorType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(mr => mr.Emoji).IsRequired().HasMaxLength(10);

            // Profile واحد يعمل reaction واحد بنفس الإيموجي لنفس الرسالة
            builder.HasIndex(mr => new { mr.MessageId, mr.ReactorProfileId, mr.ReactorType, mr.Emoji })
                   .IsUnique()
                   .HasDatabaseName("UX_MessageReaction_Unique");
        }
    }

    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            // BaseEntityLong — BIGINT PK
            // ⚠️ string FK intentional
            builder.HasOne(n => n.User)
                   .WithMany(u => u.Notifications)
                   .HasForeignKey(n => n.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(n => n.UserId).IsRequired().HasMaxLength(450);
            builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
            builder.Property(n => n.Body).IsRequired().HasMaxLength(1000);

            builder.Property(n => n.Channel)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // أهم index — المستخدم يشوف الإشعارات غير المقروءة
            builder.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt })
                   .HasDatabaseName("IX_Notification_UserUnread");
        }
    }

    public class NotificationSettingConfiguration : IEntityTypeConfiguration<NotificationSetting>
    {
        public void Configure(EntityTypeBuilder<NotificationSetting> builder)
        {
            // ⚠️ string FK intentional
            builder.HasOne(ns => ns.User)
                   .WithMany(u => u.NotificationSettings)
                   .HasForeignKey(ns => ns.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(ns => ns.UserId).IsRequired().HasMaxLength(450);

            builder.Property(ns => ns.Channel)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            // User له setting واحد لكل channel
            builder.HasIndex(ns => new { ns.UserId, ns.Channel })
                   .IsUnique()
                   .HasDatabaseName("UX_NotificationSetting_UserChannel");
        }
    }


    // ════════════════════════════════════════════════════════════
    // [10] REVIEWS
    // ════════════════════════════════════════════════════════════

    public class ContractReviewConfiguration : IEntityTypeConfiguration<ContractReview>
    {
        public void Configure(EntityTypeBuilder<ContractReview> builder)
        {
            builder.HasOne(cr => cr.Contract)
                   .WithMany(c => c.Reviews)
                   .HasForeignKey(cr => cr.ContractId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(cr => cr.ReviewerType)
                   .HasConversion<string>()
                   .HasMaxLength(40);

            builder.Property(cr => cr.OverallRating).HasColumnType("decimal(3,2)");
            builder.Property(cr => cr.QualityRating).HasColumnType("decimal(3,2)");
            builder.Property(cr => cr.TimelinessRating).HasColumnType("decimal(3,2)");
            builder.Property(cr => cr.CommunicationRating).HasColumnType("decimal(3,2)");
            builder.Property(cr => cr.ValueRating).HasColumnType("decimal(3,2)");
            builder.Property(cr => cr.Comment).HasMaxLength(2000);

            // كل profile يقيّم مرة واحدة فقط لكل contract (per direction)
            builder.HasIndex(cr => new { cr.ContractId, cr.ReviewerProfileId, cr.ReviewerType })
                   .IsUnique()
                   .HasDatabaseName("UX_ContractReview_ReviewerPerContract");
        }
    }

    public class OrderReviewConfiguration : IEntityTypeConfiguration<OrderReview>
    {
        public void Configure(EntityTypeBuilder<OrderReview> builder)
        {
            builder.HasOne(or => or.Order)
                   .WithMany(o => o.Reviews)
                   .HasForeignKey(or => or.OrderId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(or => or.ReviewerType)
                   .HasConversion<string>()
                   .HasMaxLength(40);

            builder.Property(or => or.OverallRating).HasColumnType("decimal(3,2)");
            builder.Property(or => or.QualityRating).HasColumnType("decimal(3,2)");
            builder.Property(or => or.TimelinessRating).HasColumnType("decimal(3,2)");
            builder.Property(or => or.CommunicationRating).HasColumnType("decimal(3,2)");
            builder.Property(or => or.ValueRating).HasColumnType("decimal(3,2)");
            builder.Property(or => or.Comment).HasMaxLength(2000);

            // كل profile يقيّم مرة واحدة فقط لكل order (per direction)
            builder.HasIndex(or => new { or.OrderId, or.ReviewerProfileId, or.ReviewerType })
                   .IsUnique()
                   .HasDatabaseName("UX_OrderReview_ReviewerPerOrder");
        }
    }


    // ════════════════════════════════════════════════════════════
    // [11] DISPUTES & EVIDENCES
    // ════════════════════════════════════════════════════════════

    public class ContractDisputeConfiguration : IEntityTypeConfiguration<ContractDispute>
    {
        public void Configure(EntityTypeBuilder<ContractDispute> builder)
        {
            builder.HasOne(cd => cd.Contract)
                   .WithMany(c => c.Disputes)
                   .HasForeignKey(cd => cd.ContractId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ⚠️ string FK intentional — nullable Admin
            builder.HasOne(cd => cd.AdminUser)
                   .WithMany()
                   .HasForeignKey(cd => cd.AdminUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(cd => cd.AdminUserId).HasMaxLength(450);

            builder.Property(cd => cd.InitiatorType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(cd => cd.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(cd => cd.ResolutionType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(cd => cd.Reason).IsRequired().HasMaxLength(200);
            builder.Property(cd => cd.Description).HasMaxLength(3000);

            builder.Property(cd => cd.RefundAmount)
                   .HasColumnType("decimal(18,2)");
        }
    }

    public class OrderDisputeConfiguration : IEntityTypeConfiguration<OrderDispute>
    {
        public void Configure(EntityTypeBuilder<OrderDispute> builder)
        {
            builder.HasOne(od => od.Order)
                   .WithMany(o => o.Disputes)
                   .HasForeignKey(od => od.OrderId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(od => od.AdminUser)
                   .WithMany()
                   .HasForeignKey(od => od.AdminUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(od => od.AdminUserId).HasMaxLength(450);

            builder.Property(od => od.InitiatorType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(od => od.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(od => od.ResolutionType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(od => od.Reason).IsRequired().HasMaxLength(200);
            builder.Property(od => od.Description).HasMaxLength(3000);

            builder.Property(od => od.RefundAmount)
                   .HasColumnType("decimal(18,2)");
        }
    }

    public class MilestoneDisputeConfiguration : IEntityTypeConfiguration<MilestoneDispute>
    {
        public void Configure(EntityTypeBuilder<MilestoneDispute> builder)
        {
            builder.HasOne(md => md.Milestone)
                   .WithMany(m => m.Disputes)
                   .HasForeignKey(md => md.MilestoneId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(md => md.AdminUser)
                   .WithMany()
                   .HasForeignKey(md => md.AdminUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(md => md.AdminUserId).HasMaxLength(450);

            builder.Property(md => md.InitiatorType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(md => md.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(md => md.ResolutionType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(md => md.Reason).IsRequired().HasMaxLength(200);
            builder.Property(md => md.Description).HasMaxLength(3000);

            builder.Property(md => md.RefundAmount)
                   .HasColumnType("decimal(18,2)");
        }
    }

    public class ContractDisputeEvidenceConfiguration : IEntityTypeConfiguration<ContractDisputeEvidence>
    {
        public void Configure(EntityTypeBuilder<ContractDisputeEvidence> builder)
        {
            // ✅ v5.2: FK إجباري NOT NULL — بدل nullable polymorphic
            builder.HasOne(ce => ce.ContractDispute)
                   .WithMany(cd => cd.Evidence)
                   .HasForeignKey(ce => ce.ContractDisputeId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(ce => ce.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(ce => ce.FileName).IsRequired().HasMaxLength(255);
            builder.Property(ce => ce.FileType).IsRequired().HasMaxLength(100);
            builder.Property(ce => ce.Description).HasMaxLength(500);
        }
    }

    public class OrderDisputeEvidenceConfiguration : IEntityTypeConfiguration<OrderDisputeEvidence>
    {
        public void Configure(EntityTypeBuilder<OrderDisputeEvidence> builder)
        {
            // ✅ v5.2: FK إجباري NOT NULL — بدل nullable polymorphic
            builder.HasOne(oe => oe.OrderDispute)
                   .WithMany(od => od.Evidence)
                   .HasForeignKey(oe => oe.OrderDisputeId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(oe => oe.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(oe => oe.FileName).IsRequired().HasMaxLength(255);
            builder.Property(oe => oe.FileType).IsRequired().HasMaxLength(100);
            builder.Property(oe => oe.Description).HasMaxLength(500);
        }
    }

    public class MilestoneDisputeEvidenceConfiguration : IEntityTypeConfiguration<MilestoneDisputeEvidence>
    {
        public void Configure(EntityTypeBuilder<MilestoneDisputeEvidence> builder)
        {
            // ✅ v5.2: FK إجباري NOT NULL — بدل nullable polymorphic
            builder.HasOne(me => me.MilestoneDispute)
                   .WithMany(md => md.Evidence)
                   .HasForeignKey(me => me.MilestoneDisputeId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(me => me.FileUrl).IsRequired().HasMaxLength(500);
            builder.Property(me => me.FileName).IsRequired().HasMaxLength(255);
            builder.Property(me => me.FileType).IsRequired().HasMaxLength(100);
            builder.Property(me => me.Description).HasMaxLength(500);
        }
    }


    // ════════════════════════════════════════════════════════════
    // [12] REPORTS
    // ════════════════════════════════════════════════════════════

    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            // ⚠️ string FK intentional — polymorphic الاستثناء الوحيد المبرر
            builder.HasOne(r => r.ReportedByUser)
                   .WithMany()
                   .HasForeignKey(r => r.ReportedByUserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.ReviewedByUser)
                   .WithMany()
                   .HasForeignKey(r => r.ReviewedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(r => r.ReportedByUserId).IsRequired().HasMaxLength(450);
            builder.Property(r => r.ReviewedByUserId).HasMaxLength(450);

            builder.Property(r => r.EntityType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(r => r.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(r => r.Reason).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Description).HasMaxLength(2000);

            builder.HasIndex(r => new { r.EntityType, r.EntityId, r.Status })
                   .HasDatabaseName("IX_Report_EntityStatus");
        }
    }


    // ════════════════════════════════════════════════════════════
    // [13] SEARCH & RANKING
    // ════════════════════════════════════════════════════════════

    public class SearchRankingWeightConfiguration : IEntityTypeConfiguration<SearchRankingWeight>
    {
        public void Configure(EntityTypeBuilder<SearchRankingWeight> builder)
        {
            // ⚠️ string FK intentional — nullable Admin
            builder.HasOne(srw => srw.LastUpdatedByUser)
                   .WithMany()
                   .HasForeignKey(srw => srw.LastUpdatedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(srw => srw.LastUpdatedByUserId).HasMaxLength(450);
            builder.Property(srw => srw.FactorKey).IsRequired().HasMaxLength(100);
            builder.Property(srw => srw.FactorName).IsRequired().HasMaxLength(200);

            builder.Property(srw => srw.Weight)
                   .IsRequired()
                   .HasColumnType("decimal(5,4)");  // 0.0000 – 1.0000

            builder.HasIndex(srw => srw.FactorKey)
                   .IsUnique()
                   .HasDatabaseName("UX_SearchRankingWeight_FactorKey");
        }
    }

    public class FreelancerProfileRankingLogConfiguration : IEntityTypeConfiguration<FreelancerProfileRankingLog>
    {
        public void Configure(EntityTypeBuilder<FreelancerProfileRankingLog> builder)
        {
            // BaseEntityLong — BIGINT PK
            builder.HasOne(rl => rl.FreelancerProfile)
                   .WithMany(fp => fp.RankingLogs)
                   .HasForeignKey(rl => rl.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(rl => rl.TriggerType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(rl => rl.OldScore).HasColumnType("decimal(5,2)");
            builder.Property(rl => rl.NewScore).HasColumnType("decimal(5,2)");

            builder.HasIndex(rl => new { rl.FreelancerProfileId, rl.CreatedAt })
                   .HasDatabaseName("IX_FreelancerProfileRankingLog_ProfileDate");
        }
    }

    public class GigServiceRankingLogConfiguration : IEntityTypeConfiguration<GigServiceRankingLog>
    {
        public void Configure(EntityTypeBuilder<GigServiceRankingLog> builder)
        {
            // BaseEntityLong — BIGINT PK
            builder.HasOne(rl => rl.GigService)
                   .WithMany(gs => gs.RankingLogs)
                   .HasForeignKey(rl => rl.GigServiceId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(rl => rl.TriggerType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(rl => rl.OldScore).HasColumnType("decimal(5,2)");
            builder.Property(rl => rl.NewScore).HasColumnType("decimal(5,2)");

            builder.HasIndex(rl => new { rl.GigServiceId, rl.CreatedAt })
                   .HasDatabaseName("IX_GigServiceRankingLog_GigDate");
        }
    }

    public class FreelancerProfileFraudAlertConfiguration : IEntityTypeConfiguration<FreelancerProfileFraudAlert>
    {
        public void Configure(EntityTypeBuilder<FreelancerProfileFraudAlert> builder)
        {
            builder.HasOne(fa => fa.FreelancerProfile)
                   .WithMany(fp => fp.FraudAlerts)
                   .HasForeignKey(fa => fa.FreelancerProfileId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ⚠️ string FK intentional — nullable Admin
            builder.HasOne(fa => fa.ReviewedByUser)
                   .WithMany()
                   .HasForeignKey(fa => fa.ReviewedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(fa => fa.ReviewedByUserId).HasMaxLength(450);

            builder.Property(fa => fa.AlertType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(fa => fa.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(fa => fa.Description).HasMaxLength(1000);
        }
    }

    public class GigServiceFraudAlertConfiguration : IEntityTypeConfiguration<GigServiceFraudAlert>
    {
        public void Configure(EntityTypeBuilder<GigServiceFraudAlert> builder)
        {
            builder.HasOne(fa => fa.GigService)
                   .WithMany(gs => gs.FraudAlerts)
                   .HasForeignKey(fa => fa.GigServiceId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ⚠️ string FK intentional — nullable Admin
            builder.HasOne(fa => fa.ReviewedByUser)
                   .WithMany()
                   .HasForeignKey(fa => fa.ReviewedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(fa => fa.ReviewedByUserId).HasMaxLength(450);

            builder.Property(fa => fa.AlertType)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(fa => fa.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(fa => fa.Description).HasMaxLength(1000);
        }
    }


    // ════════════════════════════════════════════════════════════
    // [14] ADMIN
    // ════════════════════════════════════════════════════════════

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // Self-reference — Parent/Children
            builder.HasOne(c => c.Parent)
                   .WithMany(c => c.Children)
                   .HasForeignKey(c => c.ParentId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.NameAr).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Slug).IsRequired().HasMaxLength(100);
            builder.Property(c => c.IconUrl).HasMaxLength(500);

            builder.HasIndex(c => c.Slug)
                   .IsUnique()
                   .HasDatabaseName("UX_Category_Slug");
        }
    }

    public class SkillTestConfiguration : IEntityTypeConfiguration<SkillTest>
    {
        public void Configure(EntityTypeBuilder<SkillTest> builder)
        {
            builder.HasOne(st => st.Category)
                   .WithMany(c => c.SkillTests)
                   .HasForeignKey(st => st.CategoryId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(st => st.Title).IsRequired().HasMaxLength(200);
            builder.Property(st => st.Description).HasMaxLength(1000);
        }
    }

    public class IdentityVerificationConfiguration : IEntityTypeConfiguration<IdentityVerification>
    {
        public void Configure(EntityTypeBuilder<IdentityVerification> builder)
        {
            // ⚠️ string FK intentional — المستخدم المراد التحقق منه
            builder.HasOne(iv => iv.User)
                   .WithMany(u => u.IdentityVerifications)
                   .HasForeignKey(iv => iv.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            // ⚠️ string FK intentional — nullable Admin المراجع
            builder.HasOne(iv => iv.ReviewerUser)
                   .WithMany()
                   .HasForeignKey(iv => iv.ReviewerUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(iv => iv.UserId).IsRequired().HasMaxLength(450);
            builder.Property(iv => iv.ReviewerUserId).HasMaxLength(450);

            builder.Property(iv => iv.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(iv => iv.DocumentUrl).IsRequired().HasMaxLength(500);
            builder.Property(iv => iv.RejectionReason).HasMaxLength(500);

            builder.HasIndex(iv => new { iv.UserId, iv.Status })
                   .HasDatabaseName("IX_IdentityVerification_UserStatus");
        }
    }

    public class ContentReviewQueueConfiguration : IEntityTypeConfiguration<ContentReviewQueue>
    {
        public void Configure(EntityTypeBuilder<ContentReviewQueue> builder)
        {
            // ⚠️ string FK intentional
            builder.HasOne(crq => crq.SubmittedByUser)
                   .WithMany()
                   .HasForeignKey(crq => crq.SubmittedByUserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(crq => crq.AssignedToUser)
                   .WithMany()
                   .HasForeignKey(crq => crq.AssignedToUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(crq => crq.SubmittedByUserId).IsRequired().HasMaxLength(450);
            builder.Property(crq => crq.AssignedToUserId).HasMaxLength(450);

            builder.Property(crq => crq.EntityType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(crq => crq.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(crq => crq.ReviewNote).HasMaxLength(1000);

            builder.HasIndex(crq => new { crq.Status, crq.CreatedAt })
                   .HasDatabaseName("IX_ContentReviewQueue_StatusDate");
        }
    }

    public class CommissionRuleConfiguration : IEntityTypeConfiguration<CommissionRule>
    {
        public void Configure(EntityTypeBuilder<CommissionRule> builder)
        {
            // Standalone config entity — لا FK للـ AppUser
            // v5.2: AppliesTo enum + Min/MaxEarningsThreshold
            builder.Property(cr => cr.AppliesTo)
                   .HasConversion<string>()
                   .HasMaxLength(30);

            builder.Property(cr => cr.SubscriptionPlan)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(cr => cr.FreelancerLevel)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(cr => cr.PercentageRate)
                   .HasColumnType("decimal(5,4)");   // 0.0000 – 1.0000

            builder.Property(cr => cr.FixedAmount)
                   .HasColumnType("decimal(10,2)");

            builder.Property(cr => cr.MinEarningsThreshold)
                   .HasColumnType("decimal(18,2)");

            builder.Property(cr => cr.MaxEarningsThreshold)
                   .HasColumnType("decimal(18,2)");

            builder.HasIndex(cr => new { cr.AppliesTo, cr.SubscriptionPlan, cr.FreelancerLevel })
                   .HasDatabaseName("IX_CommissionRule_AppliesTo");
        }
    }

    public class SystemConnectSettingConfiguration : IEntityTypeConfiguration<SystemConnectSetting>
    {
        public void Configure(EntityTypeBuilder<SystemConnectSetting> builder)
        {
            // ⚠️ string FK intentional — nullable Admin
            builder.HasOne(scs => scs.LastUpdatedByUser)
                   .WithMany()
                   .HasForeignKey(scs => scs.LastUpdatedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(scs => scs.LastUpdatedByUserId).HasMaxLength(450);
            builder.Property(scs => scs.SettingKey).IsRequired().HasMaxLength(100);
            builder.Property(scs => scs.SettingValue).IsRequired().HasMaxLength(500);
            builder.Property(scs => scs.DataType).IsRequired().HasMaxLength(50);

            builder.HasIndex(scs => scs.SettingKey)
                   .IsUnique()
                   .HasDatabaseName("UX_SystemConnectSetting_Key");
        }
    }

    public class PlatformSettingConfiguration : IEntityTypeConfiguration<PlatformSetting>
    {
        public void Configure(EntityTypeBuilder<PlatformSetting> builder)
        {
            // ⚠️ string FK intentional — nullable Admin
            builder.HasOne(ps => ps.UpdatedByUser)
                   .WithMany()
                   .HasForeignKey(ps => ps.UpdatedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(ps => ps.UpdatedByUserId).HasMaxLength(450);

            // v5.2: Type-Safe Key enum
            builder.Property(ps => ps.Key)
                   .HasConversion<string>()
                   .HasMaxLength(60);

            builder.Property(ps => ps.Value).IsRequired().HasMaxLength(500);
            builder.Property(ps => ps.Description).HasMaxLength(500);

            builder.HasIndex(ps => ps.Key)
                   .IsUnique()
                   .HasDatabaseName("UX_PlatformSetting_Key");
        }
    }

    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            // Append-Only — Immutable — لا حذف ولا تعديل
            // ⚠️ string FK intentional
            builder.HasOne(al => al.AdminUser)
                   .WithMany()
                   .HasForeignKey(al => al.AdminUserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(al => al.AdminUserId).IsRequired().HasMaxLength(450);
            builder.Property(al => al.Action).IsRequired().HasMaxLength(200);
            builder.Property(al => al.EntityType).IsRequired().HasMaxLength(100);
            builder.Property(al => al.Description).HasMaxLength(2000);
            builder.Property(al => al.IpAddress).HasMaxLength(50);

            builder.HasIndex(al => new { al.AdminUserId, al.CreatedAt })
                   .HasDatabaseName("IX_AuditLog_AdminDate");

            builder.HasIndex(al => new { al.EntityType, al.EntityId })
                   .HasDatabaseName("IX_AuditLog_EntityType");
        }
    }
}
