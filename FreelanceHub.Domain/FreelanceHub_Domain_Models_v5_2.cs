// ============================================================
// FreelanceHub — Domain Models (All-in-One)
// Version  : v5.2
// Updated  : v5.1 → v5.2 — معالجة 8 فجوات بين الـ Domain وSRS:
//
//  ① DeliveryFile    → حذف nullable FK polymorphic، استبدل بـ كيانَين منفصلَين:
//                      OrderDeliveryFile + MilestoneDeliveryFile (FK إجباري NOT NULL في كلٍّ منهما)
//  ② DisputeEvidence → حذف nullable FK polymorphic، استبدل بـ ثلاثة كيانات منفصلة:
//                      ContractDisputeEvidence + OrderDisputeEvidence + MilestoneDisputeEvidence
//  ③ CommissionRule  → أضيف حقل AppliesTo (enum) + MinEarningsThreshold + MaxEarningsThreshold
//                      لدعم نسب متدرّجة وتوثيق رسوم النشر + رسوم السحب
//  ④ Order           → أضيف AutoApproveAt (الـ 48 ساعة — يُعيَّن عند الإرسال)
//  ⑤ Milestone       → أضيف AutoApproveAt (نفس الـ 48 ساعة)
//  ⑥ WalletTransaction → أضيف AvailableForWithdrawalAt (الـ 7 أيام — Hold بعد التحرير)
//  ⑦ Project         → أضيف PostingFeeAmount + PostingFeeStatus (تتبّع رسوم نشر المشروع)
//  ⑧ PlatformSetting → أضيف enum PlatformSettingKey لضمان Type Safety على المفاتيح الحرجة
//
// v5.1 → v5.0 — إكمال الـ fluent config الناقص في OnModelCreating
// Pattern  : ASP.NET Identity + BaseEntity + BaseEntityLong
// ============================================================
//
// 📁 LOGICAL STRUCTURE (مدمجة في ملف واحد):
//   [1]  Common        → BaseEntity, BaseEntityLong
//   [2]  Enums         → كل الـ Enums (38 enum)
//   [3]  Identity      → AppUser
//   [4]  Profiles      → FreelancerProfile, ClientProfile, FreelancerExperience, FreelancerCertification
//   [5]  Skills        → FreelancerSkill, PortfolioItem, PortfolioAttachment, SkillTestResult
//   [6]  Gigs          → GigService, GigPackage, GigAddon, GigImage, GigTag, GigFaq
//   [7]  Projects      → Project, ProjectSkill, ProjectAttachment, Proposal, ProposalAttachment, CounterOffer
//   [8]  Contracts     → Contract, Milestone
//                        + ContractEscrow, MilestoneEscrow  (بدل EscrowTransaction)
//   [9]  Orders        → Order, OrderAddon, OrderDeliveryFile, MilestoneDeliveryFile
//                        + OrderEscrow                      (بدل EscrowTransaction)
//                        + OrderDelivery, MilestoneDelivery (بدل Delivery)
//  [10]  Financial     → Wallet, WalletTransaction, ConnectBalance, ConnectTransaction,
//                         ConnectPurchase, Subscription
//                        + OrderInvoice, ContractInvoice,
//                          SubscriptionInvoice, ConnectPurchaseInvoice  (بدل Invoice)
//  [11]  Communication → MessageThread, Message, MessageAttachment, MessageReaction,
//                         Notification, NotificationSetting
//  [12]  Reviews       → DisputeEvidence → حُذف وحلّت محلّه 3 كيانات:
//                        ContractDisputeEvidence + OrderDisputeEvidence + MilestoneDisputeEvidence
//                        Report
//                        + ContractReview, OrderReview       (بدل Review)
//                        + ContractDispute, OrderDispute, MilestoneDispute  (بدل Dispute)
//  [13]  Search        → SearchRankingWeight
//                        + FreelancerProfileRankingLog, GigServiceRankingLog  (بدل SearchRankingLog)
//                        + FreelancerProfileFraudAlert, GigServiceFraudAlert  (بدل FraudDetectionAlert)
//  [14]  Admin         → Category, SkillTest, IdentityVerification, ContentReviewQueue,
//                         CommissionRule, SystemConnectSetting, PlatformSetting, AuditLog
//  [15]  EF Config     → FreelanceHubDbContext.OnModelCreating (كل علاقات الـ v5.0)
//
// ════════════════════════════════════════════════════════════
// 🔄 CHANGES v4.0 → v5.0
// ════════════════════════════════════════════════════════════
//
//  REMOVED (7 كيانات)          REPLACED BY
//  ─────────────────────────── ────────────────────────────────────────────────────────
//  EscrowTransaction           ContractEscrow | OrderEscrow | MilestoneEscrow
//  Delivery                    OrderDelivery  | MilestoneDelivery
//  Review                      ContractReview | OrderReview
//  Dispute                     ContractDispute | OrderDispute | MilestoneDispute
//  Invoice                     OrderInvoice | ContractInvoice |
//                              SubscriptionInvoice | ConnectPurchaseInvoice
//  SearchRankingLog            FreelancerProfileRankingLog | GigServiceRankingLog
//  FraudDetectionAlert         FreelancerProfileFraudAlert | GigServiceFraudAlert
//
//  ADDED (18 كيانات جديدة — FK إجباري NOT NULL في كل منهم)
//
// ⚠️ STRING FKs (intentional — ترفع لـ IdentityUser.Id):
//   UserId في: FreelancerProfile, ClientProfile, Wallet, ConnectBalance,
//              ConnectTransaction, ConnectPurchase, Subscription,
//              OrderInvoice, ContractInvoice, SubscriptionInvoice, ConnectPurchaseInvoice,
//              Notification, NotificationSetting, IdentityVerification
//   SenderUserId في: Message
//   AdminUserId / ReviewerUserId / LastUpdatedByUserId / UpdatedByUserId / ReviewedByUserId
//   في: ContractDispute, OrderDispute, MilestoneDispute, Report,
//       IdentityVerification, SystemConnectSetting,
//       SearchRankingWeight, PlatformSetting,
//       FreelancerProfileFraudAlert, GigServiceFraudAlert, AuditLog
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

// ════════════════════════════════════════════════════════════
// [1] COMMON — BASE CLASSES
// ════════════════════════════════════════════════════════════

namespace FreelanceHub.Domain.Common
{
    // ─── BaseEntity ──────────────────────────────────────────
    // بترث منها معظم الـ Entities (int PK)
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

    // ─── BaseEntityLong ───────────────────────────────────────
    // للجداول ذات الحجم العالي جداً — BIGINT PK
    // بترث منها: Message, Notification,
    //            FreelancerProfileRankingLog, GigServiceRankingLog
    public abstract class BaseEntityLong
    {
        public long Id { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}


// ════════════════════════════════════════════════════════════
// [2] ENUMS
// ════════════════════════════════════════════════════════════

namespace FreelanceHub.Domain.Enums
{
    // ── IDENTITY & USER ──────────────────────────────────────
    public enum UserRole { Client = 0, Freelancer = 1, Admin = 2, SuperAdmin = 3 }
    public enum FreelancerLevel { New = 0, Active = 1, Pro = 2, TopRated = 3 }

    // ── SKILLS ───────────────────────────────────────────────
    public enum SkillLevel { Beginner = 0, Intermediate = 1, Expert = 2 }

    // ── PROJECTS ─────────────────────────────────────────────
    public enum ProjectType { FixedPrice = 0, Hourly = 1, MilestoneBased = 2 }
    public enum ProjectVisibility { Public = 0, InviteOnly = 1 }
    public enum ExpectedDuration { LessThanOneWeek = 0, OneToTwoWeeks = 1, OneMonth = 2, MoreThanOneMonth = 3 }

    public enum ProjectStatus
    {
        Draft = 0, PendingReview = 1, Published = 2, InProgress = 3,
        UnderReview = 4, RevisionRequested = 5, Completed = 6,
        Disputed = 7, Cancelled = 8, Expired = 9
    }

    // ── GIGS ─────────────────────────────────────────────────
    public enum GigStatus { Draft = 0, UnderReview = 1, Active = 2, Paused = 3, Rejected = 4, Suspended = 5 }
    public enum PackageLevel { Basic = 0, Standard = 1, Advanced = 2 }

    // ── PROPOSALS ────────────────────────────────────────────
    public enum ProposalStatus { Pending = 0, Accepted = 1, Rejected = 2, Withdrawn = 3, CounterOffered = 4 }
    public enum CounterOfferStatus { Pending = 0, Accepted = 1, Rejected = 2 }
    public enum PartyRole { Client = 1, Freelancer = 2 }

    // ── CONTRACTS & MILESTONES ───────────────────────────────
    public enum ContractStatus { Active = 0, Completed = 1, Disputed = 2, Cancelled = 3 }
    public enum MilestoneStatus { Pending = 0, Funded = 1, InProgress = 2, Delivered = 3, Approved = 4, Disputed = 5, Cancelled = 6 }

    // ── ORDERS ───────────────────────────────────────────────
    public enum OrderStatus
    {
        Pending = 0, Active = 1, Delivered = 2, UnderReview = 3,
        RevisionRequested = 4, Completed = 5, Disputed = 6, Cancelled = 7
    }

    // ── ESCROW & PAYMENTS ────────────────────────────────────
    // ✅ v5.0: EscrowRefType / DeliveryRefType حُذفا نهائيًا
    //    الفصل صار بالكيانات المتخصصة (ContractEscrow / OrderEscrow / MilestoneEscrow إلخ)
    public enum EscrowStatus { Pending = 0, Held = 1, PendingRelease = 2, Released = 3, Disputed = 4, Refunded = 5, PartialRefund = 6 }

    // ── REVIEWS ──────────────────────────────────────────────
    // ✅ v5.0: ReviewRefType حُذف — الفصل صار بـ ContractReview / OrderReview
    public enum ReviewerType { ClientReviewingFreelancer = 0, FreelancerReviewingClient = 1 }

    // ── DISPUTES ─────────────────────────────────────────────
    // ✅ v5.0: DisputeRefType حُذف — الفصل صار بـ ContractDispute / OrderDispute / MilestoneDispute
    public enum DisputeStatus { Open = 0, UnderReview = 1, Resolved = 2, Closed = 3 }
    public enum DisputeResolution { FullRefund = 0, PartialRefund = 1, ReleasedToFreelancer = 2, Cancelled = 3 }

    // ── FINANCIAL — WALLET ───────────────────────────────────
    public enum WalletTxType { Credit = 0, Debit = 1, Commission = 2, Refund = 3, Withdrawal = 4 }
    public enum WalletTxStatus { Pending = 0, Completed = 1, Failed = 2 }

    // ── SUBSCRIPTIONS ────────────────────────────────────────
    public enum SubscriptionPlan { Free = 0, Basic = 1, Pro = 2, Business = 3 }

    // ── INVOICES ─────────────────────────────────────────────
    // ✅ v5.0: InvoiceRefType حُذف — الفصل صار بـ 4 كيانات منفصلة
    public enum InvoiceStatus { Pending = 0, Paid = 1, Refunded = 2 }

    // ── COMMUNICATION ────────────────────────────────────────
    public enum MessageType { Text = 0, Image = 1, File = 2, Audio = 3, Video = 4, System = 5 }
    public enum NotifChannel { InApp = 0, Email = 1, SMS = 2, Push = 3 }

    // ── ADMIN / SYSTEM ───────────────────────────────────────
    public enum VerificationStatus { Pending = 0, Approved = 1, Rejected = 2 }
    public enum ContentEntityType { Project = 0, Gig = 1 }
    public enum ContentReviewStatus { Pending = 0, InReview = 1, Approved = 2, Rejected = 3 }
    public enum ReportStatus { Pending = 0, Resolved = 1, Dismissed = 2 }

    // ── CONNECTS SYSTEM — SRS §22 ─────────────────────────────
    public enum ConnectsOperationMode { Unlimited = 0, MonthlyCap = 1, ConnectsOnly = 2, Hybrid = 3 }
    public enum ConnectTxType { MonthlyReset = 0, Purchase = 1, AdminGrant = 2, Spend = 3, Refund = 4, Expiry = 5 }
    public enum ConnectTxRefType { Proposal = 0, GigPublish = 1, Boost = 2, Manual = 3, System = 4 }

    // ── COMMISSION — v5.2 ─────────────────────────────────────
    // يوضّح على أي عملية تُطبَّق القاعدة (مشروع / Gig / نشر / سحب / إلخ)
    public enum CommissionAppliesTo
    {
        ProjectContract = 0,   // 10% على مشاريع بالعروض
        GigOrder = 1,   // 15% على الخدمات الجاهزة
        ProjectPosting = 2,   // 5% رسوم نشر المشروع من العميل
        Withdrawal = 3,   // $0.50 ثابتة + 1% عند السحب
    }

    // ── PLATFORM SETTINGS — v5.2 (Type-Safe Keys) ─────────────
    // يُستخدم في تحديد القيم الحرجة المخزونة في PlatformSetting
    // يضمن عدم الخطأ الإملائي عند قراءة الإعدادات من الـ Application Layer
    public enum PlatformSettingKey
    {
        AutoApproveDeliveryHours = 0,   // default: 48   — §3.3 + §6.1
        WithdrawHoldDays = 1,   // default: 7    — §6.1
        MaxFreeRevisions = 2,   // default: 3    — §3.3 + §5.3
        ProjectExpiryDays = 3,   // default: 30   — §3.3
        MinWithdrawAmountUsd = 4,   // default: 10   — §2
        ProjectPostingFeePercent = 5,   // default: 5    — §3.3 + §6.2
        WithdrawalFixedFeeUsd = 6,   // default: 0.50 — §6.2
        WithdrawalPercentFee = 7,   // default: 1    — §6.2
        ConnectRefundWindowHours = 8,   // default: 24   — §4.2 + §22
    }

    // ── SEARCH & RANKING — SRS §23 ────────────────────────────
    public enum ScoreTriggerType { DailyJob = 0, OrderCompleted = 1, ReviewReceived = 2, LevelUp = 3, BoostExpired = 4, BoostActivated = 5, AdminManual = 6 }
    public enum FraudAlertType { RatingCluster = 0, RankFarming = 1, RapidCancellation = 2, SuspiciousBoost = 3, DuplicateAccount = 4 }
    public enum FraudAlertStatus { Open = 0, Reviewed = 1, Dismissed = 2, Escalated = 3 }
}


// ════════════════════════════════════════════════════════════
// [3] IDENTITY
// ════════════════════════════════════════════════════════════

namespace FreelanceHub.Domain.Entities
{
    using FreelanceHub.Domain.Common;
    using FreelanceHub.Domain.Enums;

    // ─── AppUser ─────────────────────────────────────────────
    // ROOT ENTITY — بترث من IdentityUser (string PK)
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
        public string? ProfilePhotoUrl { get; set; }
        public UserRole Role { get; set; } = UserRole.Client;
        public bool IsVerified { get; set; }
        public string? PaypalPayerId { get; set; }
        public DateTimeOffset? LastActiveAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public FreelancerProfile? FreelancerProfile { get; set; }
        public ClientProfile? ClientProfile { get; set; }
        public Wallet? Wallet { get; set; }
        public ConnectBalance? ConnectBalance { get; set; }
        public ICollection<Subscription>? Subscriptions { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
        public ICollection<NotificationSetting>? NotificationSettings { get; set; }
        public ICollection<IdentityVerification>? IdentityVerifications { get; set; }
        // v5.0: كل فاتورة في جدولها — الـ AppUser بيـ navigate لكل نوع منفصل
        public ICollection<OrderInvoice>? OrderInvoices { get; set; }
        public ICollection<ContractInvoice>? ContractInvoices { get; set; }
        public ICollection<SubscriptionInvoice>? SubscriptionInvoices { get; set; }
        public ICollection<ConnectPurchaseInvoice>? ConnectPurchaseInvoices { get; set; }
    }


    // ════════════════════════════════════════════════════════
    // [4] PROFILES
    // ════════════════════════════════════════════════════════

    // ─── FreelancerProfile ───────────────────────────────────
    public class FreelancerProfile : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public string Title { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public decimal? HourlyRate { get; set; }
        public FreelancerLevel Level { get; set; } = FreelancerLevel.New;

        // ─── Computed Stats ──────────────────────────────────
        public decimal AvgRating { get; set; }
        public int TotalReviews { get; set; }
        public decimal CompletionRate { get; set; }
        public decimal? ResponseTimeHrs { get; set; }
        public decimal TotalEarnings { get; set; }
        public int ActiveOrdersCount { get; set; }
        public string? ProfileSlug { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GitHubUrl { get; set; }

        // ─── Suspension ──────────────────────────────────────
        public bool IsSuspended { get; set; }
        public DateTimeOffset? SuspendedAt { get; set; }
        public string? SuspendReason { get; set; }

        // ─── Score Factor Counters ────────────────────────────
        public int CancellationCount30Days { get; set; }
        public int OnTimeDeliveryCount { get; set; }
        public int TotalDeliveries { get; set; }

        // ─── Search & Ranking (SRS §23.5) ────────────────────
        public float SearchScore { get; set; }
        public DateTimeOffset? LastScoreCalculatedAt { get; set; }
        public bool NewcomerBoostActive { get; set; }
        public DateTimeOffset? NewcomerBoostExpiry { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public AppUser User { get; set; } = null!;
        public ICollection<FreelancerSkill>? Skills { get; set; }
        public ICollection<PortfolioItem>? PortfolioItems { get; set; }
        public ICollection<SkillTestResult>? SkillTestResults { get; set; }
        public ICollection<FreelancerExperience>? Experiences { get; set; }
        public ICollection<FreelancerCertification>? Certifications { get; set; }
        public ICollection<GigService>? GigServices { get; set; }
        public ICollection<Proposal>? Proposals { get; set; }
        public ICollection<Contract>? Contracts { get; set; }
        public ICollection<Order>? Orders { get; set; }
        // v5.0: Deliveries منفصلة
        public ICollection<OrderDelivery>? OrderDeliveries { get; set; }
        public ICollection<MilestoneDelivery>? MilestoneDeliveries { get; set; }
        public ICollection<MessageThread>? MessageThreads { get; set; }
        // v5.0: RankingLogs + FraudAlerts منفصلة
        public ICollection<FreelancerProfileRankingLog>? RankingLogs { get; set; }
        public ICollection<FreelancerProfileFraudAlert>? FraudAlerts { get; set; }
    }

    // ─── ClientProfile ───────────────────────────────────────
    public class ClientProfile : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public string? CompanyName { get; set; }
        public string? Website { get; set; }
        public string? Description { get; set; }
        public string? Country { get; set; }

        // ─── Computed Stats ──────────────────────────────────
        public int PostedProjectsCount { get; set; }
        public int HiredCount { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AvgRating { get; set; }
        public int TotalReviews { get; set; }

        // ─── Suspension ──────────────────────────────────────
        public bool IsSuspended { get; set; }
        public DateTimeOffset? SuspendedAt { get; set; }
        public string? SuspendReason { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public AppUser User { get; set; } = null!;
        public ICollection<Project>? Projects { get; set; }
        public ICollection<Order>? Orders { get; set; }
        public ICollection<Contract>? Contracts { get; set; }
        public ICollection<MessageThread>? MessageThreads { get; set; }
    }

    // ─── FreelancerExperience ────────────────────────────────
    public class FreelancerExperience : BaseEntity
    {
        public int FreelancerProfileId { get; set; }
        public string JobTitle { get; set; } = null!;
        public string Company { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string? Description { get; set; }

        public FreelancerProfile FreelancerProfile { get; set; } = null!;
    }

    // ─── FreelancerCertification ─────────────────────────────
    public class FreelancerCertification : BaseEntity
    {
        public int FreelancerProfileId { get; set; }
        public string Name { get; set; } = null!;
        public string Institution { get; set; } = null!;
        public DateOnly IssueDate { get; set; }
        public string? FileUrl { get; set; }

        public FreelancerProfile FreelancerProfile { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [5] SKILLS
    // ════════════════════════════════════════════════════════

    // ─── FreelancerSkill ─────────────────────────────────────
    public class FreelancerSkill : BaseEntity
    {
        public int FreelancerProfileId { get; set; }
        public string SkillName { get; set; } = null!;
        public SkillLevel SkillLevel { get; set; } = SkillLevel.Intermediate;

        public FreelancerProfile FreelancerProfile { get; set; } = null!;
    }

    // ─── PortfolioItem ───────────────────────────────────────
    public class PortfolioItem : BaseEntity
    {
        public int FreelancerProfileId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ExternalUrl { get; set; }
        public int SortOrder { get; set; }

        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public ICollection<PortfolioAttachment>? Attachments { get; set; }
    }

    // ─── PortfolioAttachment ─────────────────────────────────
    public class PortfolioAttachment : BaseEntity
    {
        public int PortfolioItemId { get; set; }
        public string FileUrl { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }
        public string FileType { get; set; } = null!;

        public PortfolioItem PortfolioItem { get; set; } = null!;
    }

    // ─── SkillTestResult ─────────────────────────────────────
    public class SkillTestResult : BaseEntity
    {
        public int FreelancerProfileId { get; set; }
        public int TestId { get; set; }
        public int Score { get; set; }
        public bool Passed { get; set; }
        public DateTimeOffset TakenAt { get; set; }

        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public SkillTest SkillTest { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [6] GIGS
    // ════════════════════════════════════════════════════════

    // ─── GigService ──────────────────────────────────────────
    public class GigService : BaseEntity
    {
        public int FreelancerProfileId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public GigStatus Status { get; set; } = GigStatus.Draft;
        public string? PreviewVideoUrl { get; set; }
        public string? AdminReviewNote { get; set; }

        // ─── Computed Stats ──────────────────────────────────
        public int OrdersCount { get; set; }
        public decimal AvgRating { get; set; }
        public int TotalReviews { get; set; }
        public DateTimeOffset? PublishedAt { get; set; }

        // ─── Search & Ranking ────────────────────────────────
        public float SearchScore { get; set; }
        public DateTimeOffset? LastScoreCalculatedAt { get; set; }
        public bool IsBoosted { get; set; }
        public DateTimeOffset? BoostExpiresAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<GigPackage>? Packages { get; set; }
        public ICollection<GigAddon>? Addons { get; set; }
        public ICollection<GigImage>? Images { get; set; }
        public ICollection<GigTag>? Tags { get; set; }
        public ICollection<GigFaq>? FAQs { get; set; }
        public ICollection<Order>? Orders { get; set; }
        // v5.0: RankingLogs + FraudAlerts منفصلة
        public ICollection<GigServiceRankingLog>? RankingLogs { get; set; }
        public ICollection<GigServiceFraudAlert>? FraudAlerts { get; set; }
    }

    // ─── GigPackage ──────────────────────────────────────────
    public class GigPackage : BaseEntity
    {
        public int GigId { get; set; }
        public PackageLevel Level { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int DeliveryDays { get; set; }
        public int Revisions { get; set; } = 1;
        public string? FeaturesJson { get; set; }

        public GigService GigService { get; set; } = null!;
        public ICollection<Order>? Orders { get; set; }
    }

    // ─── GigAddon ────────────────────────────────────────────
    public class GigAddon : BaseEntity
    {
        public int GigId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int? DeliveryDays { get; set; }

        public GigService GigService { get; set; } = null!;
        public ICollection<OrderAddon>? OrderAddons { get; set; }
    }

    // ─── GigImage ────────────────────────────────────────────
    public class GigImage : BaseEntity
    {
        public int GigId { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int SortOrder { get; set; }

        public GigService GigService { get; set; } = null!;
    }

    // ─── GigTag ──────────────────────────────────────────────
    public class GigTag : BaseEntity
    {
        public int GigId { get; set; }
        public string TagName { get; set; } = null!;

        public GigService GigService { get; set; } = null!;
    }

    // ─── GigFaq ──────────────────────────────────────────────
    public class GigFaq : BaseEntity
    {
        public int GigId { get; set; }
        public string Question { get; set; } = null!;
        public string Answer { get; set; } = null!;
        public int SortOrder { get; set; }

        public GigService GigService { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [7] PROJECTS
    // ════════════════════════════════════════════════════════

    // ─── Project ─────────────────────────────────────────────
    public class Project : BaseEntity
    {
        public int ClientProfileId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal? BudgetMin { get; set; }
        public decimal? BudgetMax { get; set; }
        public decimal? BudgetFixed { get; set; }
        public ProjectType Type { get; set; } = ProjectType.FixedPrice;
        public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
        public ProjectVisibility Visibility { get; set; } = ProjectVisibility.Public;
        public ExpectedDuration ExpectedDuration { get; set; } = ExpectedDuration.LessThanOneWeek;
        public int ProposalsCount { get; set; }
        public string? AdminReviewNote { get; set; }
        public DateTimeOffset? PublishedAt { get; set; }
        public DateTimeOffset? DeadlineAt { get; set; }
        public DateTimeOffset? ClosedAt { get; set; }

        // v5.2: §3.3 + §6.2 — رسوم نشر المشروع (5% من BudgetMin — قابل للإلغاء في الخطط المدفوعة)
        // تُحسب وتُسجَّل عند الضغط على "نشر" — تُخصم من Wallet العميل
        // القيمة null تعني إما مشروع Draft أو أن الخطة المدفوعة أعفت منها
        public decimal? PostingFeeAmount { get; set; }
        public InvoiceStatus? PostingFeeStatus { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public ClientProfile ClientProfile { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<ProjectSkill>? Skills { get; set; }
        public ICollection<ProjectAttachment>? Attachments { get; set; }
        public ICollection<Proposal>? Proposals { get; set; }
        public ICollection<Contract>? Contracts { get; set; }
        public ICollection<MessageThread>? MessageThreads { get; set; }
    }

    // ─── ProjectSkill ────────────────────────────────────────
    public class ProjectSkill : BaseEntity
    {
        public int ProjectId { get; set; }
        public string SkillName { get; set; } = null!;

        public Project Project { get; set; } = null!;
    }

    // ─── ProjectAttachment ───────────────────────────────────
    public class ProjectAttachment : BaseEntity
    {
        public int ProjectId { get; set; }
        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;
        public long FileSize { get; set; }
        public string FileType { get; set; } = null!;

        public Project Project { get; set; } = null!;
    }

    // ─── Proposal ────────────────────────────────────────────
    public class Proposal : BaseEntity
    {
        public int ProjectId { get; set; }
        public int FreelancerProfileId { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string CoverLetter { get; set; } = null!;
        public ProposalStatus Status { get; set; } = ProposalStatus.Pending;
        public bool IsBoosted { get; set; }
        public int ConnectsUsed { get; set; } = 2;
        public byte CounterOfferRounds { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Project Project { get; set; } = null!;
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public ICollection<ProposalAttachment>? Attachments { get; set; }
        public ICollection<CounterOffer>? CounterOffers { get; set; }
        public Contract? Contract { get; set; }
    }

    // ─── ProposalAttachment ──────────────────────────────────
    public class ProposalAttachment : BaseEntity
    {
        public int ProposalId { get; set; }
        public string FileUrl { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }

        public Proposal Proposal { get; set; } = null!;
    }

    // ─── CounterOffer ────────────────────────────────────────
    public class CounterOffer : BaseEntity
    {
        public int ProposalId { get; set; }
        public PartyRole SenderRole { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string? Message { get; set; }
        public CounterOfferStatus Status { get; set; } = CounterOfferStatus.Pending;

        public Proposal Proposal { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [8] CONTRACTS
    // ════════════════════════════════════════════════════════

    // ─── Contract ────────────────────────────────────────────
    public class Contract : BaseEntity
    {
        public int? ProjectId { get; set; }
        public int? ProposalId { get; set; }
        public int ClientProfileId { get; set; }
        public int FreelancerProfileId { get; set; }
        public string Terms { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public int FreeRevisions { get; set; } = 3;
        public ContractStatus Status { get; set; } = ContractStatus.Active;
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset? DeadlineAt { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }
        public bool ClientSigned { get; set; }
        public bool FreelancerSigned { get; set; }
        public DateTimeOffset? ClientSignedAt { get; set; }
        public DateTimeOffset? FreelancerSignedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Project? Project { get; set; }
        public Proposal? Proposal { get; set; }
        public ClientProfile ClientProfile { get; set; } = null!;
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public ICollection<Milestone>? Milestones { get; set; }
        // v5.0: Reviews + Disputes + Invoice + Escrow كل منهم في جدوله
        public ICollection<ContractReview>? Reviews { get; set; }
        public ICollection<ContractDispute>? Disputes { get; set; }
        public ContractEscrow? Escrow { get; set; }
        public ContractInvoice? Invoice { get; set; }
    }

    // ─── Milestone ───────────────────────────────────────────
    public class Milestone : BaseEntity
    {
        public int ContractId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset DueDate { get; set; }
        public MilestoneStatus Status { get; set; } = MilestoneStatus.Pending;
        public string? DeliveryNote { get; set; }
        public int SortOrder { get; set; }
        public DateTimeOffset? FundedAt { get; set; }
        public DateTimeOffset? DeliveredAt { get; set; }
        public DateTimeOffset? ApprovedAt { get; set; }
        // v5.2: §3.3 + §6.1 — يُعيَّن = DeliveredAt + 48h عند كل تسليم ميلستون
        public DateTimeOffset? AutoApproveAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Contract Contract { get; set; } = null!;
        // v5.0: كل نوع في كيانه المتخصص
        public MilestoneEscrow? Escrow { get; set; }
        public ICollection<MilestoneDelivery>? Deliveries { get; set; }
        public ICollection<MilestoneDispute>? Disputes { get; set; }
    }

    // ─── ContractEscrow ──────────────────────────────────────
    // منفصل لضمان FK إجباري (ContractId NOT NULL) وتجنب CHECK constraints معقدة.
    // علاقة One-to-One مع Contract.
    public class ContractEscrow : BaseEntity
    {
        public int ContractId { get; set; }   // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal NetAmount { get; set; }
        public EscrowStatus Status { get; set; } = EscrowStatus.Pending;
        public string? PaypalOrderId { get; set; }
        public string? PaypalCaptureId { get; set; }
        public DateTimeOffset? HeldAt { get; set; }
        public DateTimeOffset? ReleasedAt { get; set; }
        public DateTimeOffset? RefundedAt { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // ─── Navigation ──────────────────────────────────────
        public Contract Contract { get; set; } = null!;
    }

    // ─── MilestoneEscrow ─────────────────────────────────────
    // منفصل لضمان FK إجباري (MilestoneId NOT NULL) وتجنب CHECK constraints معقدة.
    // علاقة One-to-One مع Milestone.
    public class MilestoneEscrow : BaseEntity
    {
        public int MilestoneId { get; set; }   // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal NetAmount { get; set; }
        public EscrowStatus Status { get; set; } = EscrowStatus.Pending;
        public string? PaypalOrderId { get; set; }
        public string? PaypalCaptureId { get; set; }
        public DateTimeOffset? HeldAt { get; set; }
        public DateTimeOffset? ReleasedAt { get; set; }
        public DateTimeOffset? RefundedAt { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // ─── Navigation ──────────────────────────────────────
        public Milestone Milestone { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [9] ORDERS
    // ════════════════════════════════════════════════════════

    // ─── Order ───────────────────────────────────────────────
    public class Order : BaseEntity
    {
        public int GigId { get; set; }
        public int ClientProfileId { get; set; }
        public int FreelancerProfileId { get; set; }
        public int PackageId { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public string? Requirements { get; set; }
        public int RevisionCount { get; set; }
        public int MaxRevisions { get; set; } = 3;
        public DateTimeOffset? DeadlineAt { get; set; }
        public DateTimeOffset? StartedAt { get; set; }
        public DateTimeOffset? DeliveredAt { get; set; }
        public DateTimeOffset? AcceptedAt { get; set; }
        // v5.2: §3.3 + §6.1 — يُعيَّن = DeliveredAt + 48h عند كل تسليم
        // Hangfire job يراقبه ويُحوِّل الـ Order لـ Completed إذا لم يتصرف العميل
        public DateTimeOffset? AutoApproveAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public GigService GigService { get; set; } = null!;
        public ClientProfile ClientProfile { get; set; } = null!;
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public GigPackage Package { get; set; } = null!;
        public ICollection<OrderAddon>? Addons { get; set; }
        // v5.0: كل نوع في كيانه المتخصص
        public ICollection<OrderDelivery>? Deliveries { get; set; }
        public ICollection<OrderReview>? Reviews { get; set; }
        public ICollection<OrderDispute>? Disputes { get; set; }
        public ICollection<MessageThread>? MessageThreads { get; set; }
        public OrderEscrow? Escrow { get; set; }
        public OrderInvoice? Invoice { get; set; }
    }

    // ─── OrderAddon ──────────────────────────────────────────
    public class OrderAddon : BaseEntity
    {
        public int OrderId { get; set; }
        public int AddonId { get; set; }
        public decimal Price { get; set; }   // snapshot السعر وقت الشراء

        public Order Order { get; set; } = null!;
        public GigAddon Addon { get; set; } = null!;
    }

    // ─── OrderEscrow ─────────────────────────────────────────
    // منفصل لضمان FK إجباري (OrderId NOT NULL) وتجنب CHECK constraints معقدة.
    // علاقة One-to-One مع Order.
    public class OrderEscrow : BaseEntity
    {
        public int OrderId { get; set; }   // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal NetAmount { get; set; }
        public EscrowStatus Status { get; set; } = EscrowStatus.Pending;
        public string? PaypalOrderId { get; set; }
        public string? PaypalCaptureId { get; set; }
        public DateTimeOffset? HeldAt { get; set; }
        public DateTimeOffset? ReleasedAt { get; set; }
        public DateTimeOffset? RefundedAt { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // ─── Navigation ──────────────────────────────────────
        public Order Order { get; set; } = null!;
    }

    // ─── OrderDelivery ───────────────────────────────────────
    // منفصل لضمان FK إجباري (OrderId NOT NULL) وتجنب CHECK constraints معقدة.
    // One-to-Many: Order → OrderDelivery (revision يضيف record جديد)
    public class OrderDelivery : BaseEntity
    {
        public int OrderId { get; set; }              // FK إجباري NOT NULL
        public int FreelancerProfileId { get; set; }  // FK إجباري NOT NULL

        public string? Message { get; set; }
        public bool IsRevision { get; set; }
        public string? RevisionNote { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Order Order { get; set; } = null!;
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public ICollection<OrderDeliveryFile>? Files { get; set; }
    }
    // منفصل لضمان FK إجباري (MilestoneId NOT NULL) وتجنب CHECK constraints معقدة.
    // One-to-Many: Milestone → MilestoneDelivery
    public class MilestoneDelivery : BaseEntity
    {
        public int MilestoneId { get; set; }          // FK إجباري NOT NULL
        public int FreelancerProfileId { get; set; }  // FK إجباري NOT NULL

        public string? Message { get; set; }
        public bool IsRevision { get; set; }
        public string? RevisionNote { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Milestone Milestone { get; set; } = null!;
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public ICollection<MilestoneDeliveryFile>? Files { get; set; }
    }

    // ─── OrderDeliveryFile ───────────────────────────────────
    // v5.2: حذف DeliveryFile الـ polymorphic واستبدالها بكيانَين منفصلَين.
    // FK إجباري NOT NULL في كلٍّ منهما — لا nullable FKs — لا CHECK constraints.
    public class OrderDeliveryFile : BaseEntity
    {
        public int OrderDeliveryId { get; set; }   // FK إجباري NOT NULL

        public string FileUrl { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }
        public string FileType { get; set; } = null!;

        // ─── Navigation ──────────────────────────────────────
        public OrderDelivery OrderDelivery { get; set; } = null!;
    }

    // ─── MilestoneDeliveryFile ───────────────────────────────
    // v5.2: مقابل OrderDeliveryFile — نفس البنية بـ FK مختلف.
    public class MilestoneDeliveryFile : BaseEntity
    {
        public int MilestoneDeliveryId { get; set; }   // FK إجباري NOT NULL

        public string FileUrl { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }
        public string FileType { get; set; } = null!;

        // ─── Navigation ──────────────────────────────────────
        public MilestoneDelivery MilestoneDelivery { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [10] FINANCIAL
    // ════════════════════════════════════════════════════════

    // ─── Wallet ──────────────────────────────────────────────
    public class Wallet : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public decimal AvailableBalance { get; set; }
        public decimal PendingBalance { get; set; }
        public decimal WithdrawableBalance { get; set; }
        public string Currency { get; set; } = "USD";
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        public AppUser User { get; set; } = null!;
        public ICollection<WalletTransaction>? Transactions { get; set; }
    }

    // ─── WalletTransaction ───────────────────────────────────
    public class WalletTransaction : BaseEntity
    {
        public int WalletId { get; set; }
        public decimal Amount { get; set; }
        public WalletTxType Type { get; set; }
        public WalletTxStatus Status { get; set; } = WalletTxStatus.Pending;
        public string? Reference { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset? ProcessedAt { get; set; }
        // v5.2: §6.1 — يُعيَّن = ProcessedAt + 7 أيام للمعاملات من نوع Credit (تحرير Escrow)
        // يصبح null للأنواع الأخرى (Debit / Commission / Refund / Withdrawal)
        // يُقرأ من PlatformSetting[WithdrawHoldDays] ولا يُشفَّر في الكود
        public DateTimeOffset? AvailableForWithdrawalAt { get; set; }

        public Wallet Wallet { get; set; } = null!;
    }

    // ─── ConnectBalance ──────────────────────────────────────
    public class ConnectBalance : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int FreeBalance { get; set; }
        public int PurchasedBalance { get; set; }
        public int MonthlyUsedCount { get; set; }
        public DateTimeOffset LastResetAt { get; set; }
        public int TotalUsed { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        public AppUser User { get; set; } = null!;
        public ICollection<ConnectTransaction>? Transactions { get; set; }
        public ICollection<ConnectPurchase>? Purchases { get; set; }
    }

    // ─── ConnectTransaction ──────────────────────────────────
    public class ConnectTransaction : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int Amount { get; set; }
        public ConnectTxType Type { get; set; }
        public int? ReferenceId { get; set; }
        public ConnectTxRefType? ReferenceType { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
        public string? Note { get; set; }
        public int? ConnectPurchaseId { get; set; }

        public AppUser User { get; set; } = null!;
        public ConnectPurchase? ConnectPurchase { get; set; }
    }

    // ─── ConnectPurchase ─────────────────────────────────────
    public class ConnectPurchase : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int PackageSize { get; set; }
        public int RemainingAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public string? PaypalOrderId { get; set; }
        public DateTimeOffset PurchasedAt { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }

        public AppUser User { get; set; } = null!;
        public ICollection<ConnectTransaction>? Transactions { get; set; }
        // v5.0: الفاتورة في جدولها المتخصص
        public ConnectPurchaseInvoice? Invoice { get; set; }
    }

    // ─── Subscription ────────────────────────────────────────
    public class Subscription : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public SubscriptionPlan Plan { get; set; } = SubscriptionPlan.Free;
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool AutoRenew { get; set; } = true;
        public string? PaypalSubscriptionId { get; set; }
        public DateTimeOffset? CanceledAt { get; set; }

        public AppUser User { get; set; } = null!;
        // v5.0: الفاتورة في جدولها المتخصص
        public ICollection<SubscriptionInvoice>? Invoices { get; set; }
    }

    // ─── OrderInvoice ────────────────────────────────────────
    // منفصل لضمان FK إجباري (OrderId NOT NULL) وتجنب CHECK constraints معقدة.
    // علاقة One-to-One مع Order.
    public class OrderInvoice : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int OrderId { get; set; }               // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string? PaypalOrderId { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public DateTimeOffset? PaidAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public AppUser User { get; set; } = null!;
        public Order Order { get; set; } = null!;
    }

    // ─── ContractInvoice ─────────────────────────────────────
    // منفصل لضمان FK إجباري (ContractId NOT NULL) وتجنب CHECK constraints معقدة.
    // علاقة One-to-One مع Contract.
    public class ContractInvoice : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int ContractId { get; set; }             // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string? PaypalOrderId { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public DateTimeOffset? PaidAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public AppUser User { get; set; } = null!;
        public Contract Contract { get; set; } = null!;
    }

    // ─── SubscriptionInvoice ─────────────────────────────────
    // منفصل لضمان FK إجباري (SubscriptionId NOT NULL) وتجنب CHECK constraints معقدة.
    // One-to-Many: Subscription → SubscriptionInvoice (كل دورة تجديد = فاتورة جديدة)
    public class SubscriptionInvoice : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int SubscriptionId { get; set; }        // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string? PaypalOrderId { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public DateTimeOffset? PaidAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public AppUser User { get; set; } = null!;
        public Subscription Subscription { get; set; } = null!;
    }

    // ─── ConnectPurchaseInvoice ───────────────────────────────
    // منفصل لضمان FK إجباري (ConnectPurchaseId NOT NULL) وتجنب CHECK constraints معقدة.
    // علاقة One-to-One مع ConnectPurchase.
    public class ConnectPurchaseInvoice : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public int ConnectPurchaseId { get; set; }      // FK إجباري NOT NULL

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string? PaypalOrderId { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public DateTimeOffset? PaidAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public AppUser User { get; set; } = null!;
        public ConnectPurchase ConnectPurchase { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [11] COMMUNICATION
    // ════════════════════════════════════════════════════════

    // ─── MessageThread ───────────────────────────────────────
    public class MessageThread : BaseEntity
    {
        public int ClientProfileId { get; set; }
        public int FreelancerProfileId { get; set; }
        public int? ProjectId { get; set; }
        public int? OrderId { get; set; }
        public DateTimeOffset? LastMessageAt { get; set; }
        public bool IsPriority { get; set; }
        public bool IsArchived { get; set; }

        public ClientProfile ClientProfile { get; set; } = null!;
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public Project? Project { get; set; }
        public Order? Order { get; set; }
        public ICollection<Message>? Messages { get; set; }
    }

    // ─── Message ─────────────────────────────────────────────
    // Base: BaseEntityLong ⚠️ BIGINT (حجم ضخم)
    public class Message : BaseEntityLong
    {
        public int ThreadId { get; set; }
        public string SenderUserId { get; set; } = null!;   // ⚠️ intentional string
        public string? Content { get; set; }
        public string? MediaUrl { get; set; }
        public MessageType Type { get; set; } = MessageType.Text;
        public long? ReplyToId { get; set; }
        public bool IsRead { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }

        public MessageThread Thread { get; set; } = null!;
        public AppUser Sender { get; set; } = null!;
        public Message? ReplyTo { get; set; }
        public ICollection<MessageAttachment>? Attachments { get; set; }
        public ICollection<MessageReaction>? Reactions { get; set; }
    }

    // ─── MessageAttachment ───────────────────────────────────
    public class MessageAttachment : BaseEntity
    {
        public long MessageId { get; set; }   // BIGINT FK
        public string FileUrl { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public long FileSize { get; set; }
        public string FileType { get; set; } = null!;

        public Message Message { get; set; } = null!;
    }

    // ─── MessageReaction ─────────────────────────────────────
    public class MessageReaction : BaseEntity
    {
        public long MessageId { get; set; }   // BIGINT FK
        public int ReactorProfileId { get; set; }
        public PartyRole ReactorType { get; set; }
        public string Emoji { get; set; } = null!;

        public Message Message { get; set; } = null!;
    }

    // ─── Notification ────────────────────────────────────────
    // Base: BaseEntityLong ⚠️ BIGINT (حجم ضخم)
    public class Notification : BaseEntityLong
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public string Type { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? TitleAr { get; set; }
        public string Body { get; set; } = null!;
        public string? BodyAr { get; set; }
        public NotifChannel Channel { get; set; } = NotifChannel.InApp;
        public bool IsRead { get; set; }
        public string? ActionUrl { get; set; }

        public AppUser User { get; set; } = null!;
    }

    // ─── NotificationSetting ─────────────────────────────────
    public class NotificationSetting : BaseEntity
    {
        public string UserId { get; set; } = null!;   // ⚠️ intentional string
        public string EventType { get; set; } = null!;
        public bool InApp { get; set; } = true;
        public bool Email { get; set; } = true;
        public bool SMS { get; set; }
        public bool Push { get; set; } = true;

        public AppUser User { get; set; } = null!;
    }


    // ════════════════════════════════════════════════════════
    // [12] REVIEWS & DISPUTES
    // ════════════════════════════════════════════════════════

    // ─── ContractReview ──────────────────────────────────────
    // منفصل لضمان FK إجباري (ContractId NOT NULL) وتجنب CHECK constraints معقدة.
    // Double-blind: IsVisible = false حتى يقيّم الطرفان.
    // ExpiresAt = 14 يوم من إنهاء الـ Contract.
    public class ContractReview : BaseEntity
    {
        public int ContractId { get; set; }   // FK إجباري NOT NULL

        public int ReviewerProfileId { get; set; }
        public int RevieweeProfileId { get; set; }
        public ReviewerType ReviewerType { get; set; }

        // ─── Criteria: Client → Freelancer ───────────────────
        public byte? QualityRating { get; set; }
        public byte? TimelinessRating { get; set; }
        public byte? CommunicationRating { get; set; }
        public byte? ValueRating { get; set; }

        // ─── Criteria: Freelancer → Client ───────────────────
        public byte? ClarityRating { get; set; }
        public byte? ResponsivenessRating { get; set; }
        public byte? PaymentRating { get; set; }

        // ─── Shared ──────────────────────────────────────────
        public decimal OverallRating { get; set; }
        public string? Comment { get; set; }
        public string? ReviewerReply { get; set; }
        public bool IsVisible { get; set; }
        public bool IsFlagged { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset? SubmittedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Contract Contract { get; set; } = null!;
    }

    // ─── OrderReview ─────────────────────────────────────────
    // منفصل لضمان FK إجباري (OrderId NOT NULL) وتجنب CHECK constraints معقدة.
    // ExpiresAt = 14 يوم من إنهاء الـ Order.
    public class OrderReview : BaseEntity
    {
        public int OrderId { get; set; }   // FK إجباري NOT NULL

        public int ReviewerProfileId { get; set; }
        public int RevieweeProfileId { get; set; }
        public ReviewerType ReviewerType { get; set; }

        // ─── Criteria: Client → Freelancer ───────────────────
        public byte? QualityRating { get; set; }
        public byte? TimelinessRating { get; set; }
        public byte? CommunicationRating { get; set; }
        public byte? ValueRating { get; set; }

        // ─── Criteria: Freelancer → Client ───────────────────
        public byte? ClarityRating { get; set; }
        public byte? ResponsivenessRating { get; set; }
        public byte? PaymentRating { get; set; }

        // ─── Shared ──────────────────────────────────────────
        public decimal OverallRating { get; set; }
        public string? Comment { get; set; }
        public string? ReviewerReply { get; set; }
        public bool IsVisible { get; set; }
        public bool IsFlagged { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset? SubmittedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Order Order { get; set; } = null!;
    }

    // ─── ContractDispute ─────────────────────────────────────
    // منفصل لضمان FK إجباري (ContractId NOT NULL) وتجنب CHECK constraints معقدة.
    public class ContractDispute : BaseEntity
    {
        public int ContractId { get; set; }   // FK إجباري NOT NULL

        public int InitiatorProfileId { get; set; }
        public PartyRole InitiatorType { get; set; }
        public int RespondentProfileId { get; set; }
        public string? AdminUserId { get; set; }   // ⚠️ intentional string
        public string Reason { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? RespondentReply { get; set; }
        public DisputeStatus Status { get; set; } = DisputeStatus.Open;
        public string? Resolution { get; set; }
        public DisputeResolution? ResolutionType { get; set; }
        public decimal? RefundAmount { get; set; }
        public DateTimeOffset? DecidedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Contract Contract { get; set; } = null!;
        public AppUser? AdminUser { get; set; }
        public ICollection<ContractDisputeEvidence>? Evidence { get; set; }
    }

    // ─── OrderDispute ────────────────────────────────────────
    // منفصل لضمان FK إجباري (OrderId NOT NULL) وتجنب CHECK constraints معقدة.
    public class OrderDispute : BaseEntity
    {
        public int OrderId { get; set; }   // FK إجباري NOT NULL

        public int InitiatorProfileId { get; set; }
        public PartyRole InitiatorType { get; set; }
        public int RespondentProfileId { get; set; }
        public string? AdminUserId { get; set; }   // ⚠️ intentional string
        public string Reason { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? RespondentReply { get; set; }
        public DisputeStatus Status { get; set; } = DisputeStatus.Open;
        public string? Resolution { get; set; }
        public DisputeResolution? ResolutionType { get; set; }
        public decimal? RefundAmount { get; set; }
        public DateTimeOffset? DecidedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Order Order { get; set; } = null!;
        public AppUser? AdminUser { get; set; }
        public ICollection<OrderDisputeEvidence>? Evidence { get; set; }
    }

    // ─── MilestoneDispute ────────────────────────────────────
    // منفصل لضمان FK إجباري (MilestoneId NOT NULL) وتجنب CHECK constraints معقدة.
    public class MilestoneDispute : BaseEntity
    {
        public int MilestoneId { get; set; }   // FK إجباري NOT NULL

        public int InitiatorProfileId { get; set; }
        public PartyRole InitiatorType { get; set; }
        public int RespondentProfileId { get; set; }
        public string? AdminUserId { get; set; }   // ⚠️ intentional string
        public string Reason { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? RespondentReply { get; set; }
        public DisputeStatus Status { get; set; } = DisputeStatus.Open;
        public string? Resolution { get; set; }
        public DisputeResolution? ResolutionType { get; set; }
        public decimal? RefundAmount { get; set; }
        public DateTimeOffset? DecidedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public Milestone Milestone { get; set; } = null!;
        public AppUser? AdminUser { get; set; }
        public ICollection<MilestoneDisputeEvidence>? Evidence { get; set; }
    }

    // ─── ContractDisputeEvidence ─────────────────────────────
    // v5.2: حذف DisputeEvidence الـ polymorphic واستبدالها بثلاثة كيانات منفصلة.
    // FK إجباري NOT NULL في كلٍّ منها — لا nullable FKs — لا CHECK constraints.
    public class ContractDisputeEvidence : BaseEntity
    {
        public int ContractDisputeId { get; set; }   // FK إجباري NOT NULL

        public int SubmitterProfileId { get; set; }
        public PartyRole SubmitterType { get; set; }
        public string? FileUrl { get; set; }
        public string? Description { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public ContractDispute ContractDispute { get; set; } = null!;
    }

    // ─── OrderDisputeEvidence ────────────────────────────────
    public class OrderDisputeEvidence : BaseEntity
    {
        public int OrderDisputeId { get; set; }   // FK إجباري NOT NULL

        public int SubmitterProfileId { get; set; }
        public PartyRole SubmitterType { get; set; }
        public string? FileUrl { get; set; }
        public string? Description { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public OrderDispute OrderDispute { get; set; } = null!;
    }

    // ─── MilestoneDisputeEvidence ────────────────────────────
    public class MilestoneDisputeEvidence : BaseEntity
    {
        public int MilestoneDisputeId { get; set; }   // FK إجباري NOT NULL

        public int SubmitterProfileId { get; set; }
        public PartyRole SubmitterType { get; set; }
        public string? FileUrl { get; set; }
        public string? Description { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public MilestoneDispute MilestoneDispute { get; set; } = null!;
    }

    // ─── Report ──────────────────────────────────────────────
    // بلاغ على محتوى أو مستخدم — يبقى Polymorphic هنا بشكل مقصود
    // لأن الـ EntityType متنوع جداً (Gig/Project/Message/Review/User)
    // وإضافة جدول لكل نوع ستكون مبالغة غير مبررة في هذه الحالة
    public class Report : BaseEntity
    {
        public int ReporterProfileId { get; set; }
        public PartyRole ReporterType { get; set; }
        public string EntityType { get; set; } = null!;   // "Gig" | "Project" | "Message" | "Review" | "User"
        public string EntityId { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public string? Description { get; set; }
        public ReportStatus Status { get; set; } = ReportStatus.Pending;
        public string? ReviewerUserId { get; set; }   // ⚠️ intentional string

        public AppUser? ReviewerUser { get; set; }
    }


    // ════════════════════════════════════════════════════════
    // [13] SEARCH & RANKING — SRS §23
    // ════════════════════════════════════════════════════════

    // ─── SearchRankingWeight ─────────────────────────────────
    public class SearchRankingWeight : BaseEntity
    {
        public string FactorKey { get; set; } = null!;
        public string FactorName { get; set; } = null!;
        public decimal Weight { get; set; }
        public string? LastUpdatedByUserId { get; set; }   // ⚠️ intentional string

        public AppUser? LastUpdatedBy { get; set; }
    }

    // ─── FreelancerProfileRankingLog ─────────────────────────
    // منفصل لضمان FK إجباري (FreelancerProfileId NOT NULL) وتجنب CHECK constraints معقدة.
    // Base: BaseEntityLong ⚠️ BIGINT — سجل immutable بحجم ضخم.
    public class FreelancerProfileRankingLog : BaseEntityLong
    {
        public int FreelancerProfileId { get; set; }   // FK إجباري NOT NULL

        public float OldScore { get; set; }
        public float NewScore { get; set; }
        public ScoreTriggerType TriggerType { get; set; }
        /// <summary>JSON snapshot لـ SF-01 to SF-06 values + weights وقت الحساب</summary>
        public string? FactorSnapshotJson { get; set; }
        public DateTimeOffset CalculatedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
    }

    // ─── GigServiceRankingLog ────────────────────────────────
    // منفصل لضمان FK إجباري (GigServiceId NOT NULL) وتجنب CHECK constraints معقدة.
    // Base: BaseEntityLong ⚠️ BIGINT — سجل immutable بحجم ضخم.
    public class GigServiceRankingLog : BaseEntityLong
    {
        public int GigServiceId { get; set; }   // FK إجباري NOT NULL

        public float OldScore { get; set; }
        public float NewScore { get; set; }
        public ScoreTriggerType TriggerType { get; set; }
        /// <summary>JSON snapshot لـ SF-01 to SF-06 values + weights وقت الحساب</summary>
        public string? FactorSnapshotJson { get; set; }
        public DateTimeOffset CalculatedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public GigService GigService { get; set; } = null!;
    }

    // ─── FreelancerProfileFraudAlert ─────────────────────────
    // منفصل لضمان FK إجباري (FreelancerProfileId NOT NULL) وتجنب CHECK constraints معقدة.
    public class FreelancerProfileFraudAlert : BaseEntity
    {
        public int FreelancerProfileId { get; set; }   // FK إجباري NOT NULL

        public FraudAlertType AlertType { get; set; }
        public string AlertDescription { get; set; } = null!;
        public string? EvidenceJson { get; set; }
        public FraudAlertStatus Status { get; set; } = FraudAlertStatus.Open;
        public string? ReviewedByUserId { get; set; }   // ⚠️ intentional string
        public string? ReviewNote { get; set; }
        public DateTimeOffset DetectedAt { get; set; }
        public DateTimeOffset? ReviewedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public FreelancerProfile FreelancerProfile { get; set; } = null!;
        public AppUser? ReviewedBy { get; set; }
    }

    // ─── GigServiceFraudAlert ────────────────────────────────
    // منفصل لضمان FK إجباري (GigServiceId NOT NULL) وتجنب CHECK constraints معقدة.
    public class GigServiceFraudAlert : BaseEntity
    {
        public int GigServiceId { get; set; }   // FK إجباري NOT NULL

        public FraudAlertType AlertType { get; set; }
        public string AlertDescription { get; set; } = null!;
        public string? EvidenceJson { get; set; }
        public FraudAlertStatus Status { get; set; } = FraudAlertStatus.Open;
        public string? ReviewedByUserId { get; set; }   // ⚠️ intentional string
        public string? ReviewNote { get; set; }
        public DateTimeOffset DetectedAt { get; set; }
        public DateTimeOffset? ReviewedAt { get; set; }

        // ─── Navigation ──────────────────────────────────────
        public GigService GigService { get; set; } = null!;
        public AppUser? ReviewedBy { get; set; }
    }


    // ════════════════════════════════════════════════════════
    // [14] ADMIN
    // ════════════════════════════════════════════════════════

    // ─── Category ────────────────────────────────────────────
    public class Category : BaseEntity
    {
        public int? ParentId { get; set; }
        public string Name { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string? IconUrl { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public Category? Parent { get; set; }
        public ICollection<Category>? Children { get; set; }
        public ICollection<Project>? Projects { get; set; }
        public ICollection<GigService>? GigServices { get; set; }
        public ICollection<SkillTest>? SkillTests { get; set; }
    }

    // ─── SkillTest ───────────────────────────────────────────
    public class SkillTest : BaseEntity
    {
        public int CategoryId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int DurationMins { get; set; } = 30;
        public int PassingScore { get; set; } = 70;
        public bool IsActive { get; set; } = true;

        public Category Category { get; set; } = null!;
        public ICollection<SkillTestResult>? Results { get; set; }
    }

    // ─── IdentityVerification ────────────────────────────────
    public class IdentityVerification : BaseEntity
    {
        public string UserId { get; set; } = null!;         // ⚠️ intentional string
        public string IdDocumentUrl { get; set; } = null!;
        public string SelfieUrl { get; set; } = null!;
        public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
        public string? ReviewerUserId { get; set; }         // ⚠️ intentional string
        public string? RejectionReason { get; set; }
        public DateTimeOffset? ReviewedAt { get; set; }

        public AppUser User { get; set; } = null!;
        public AppUser? ReviewerUser { get; set; }
    }

    // ─── ContentReviewQueue ──────────────────────────────────
    public class ContentReviewQueue : BaseEntity
    {
        public ContentEntityType EntityType { get; set; }
        public int EntityId { get; set; }
        public string SubmittedByUserId { get; set; } = null!;   // ⚠️ intentional string
        public string? AssignedToUserId { get; set; }             // ⚠️ intentional string
        public ContentReviewStatus Status { get; set; } = ContentReviewStatus.Pending;
        public string? ReviewNote { get; set; }
        public DateTimeOffset? ReviewedAt { get; set; }

        public AppUser SubmittedBy { get; set; } = null!;
        public AppUser? AssignedTo { get; set; }
    }

    // ─── CommissionRule ──────────────────────────────────────
    // v5.2: أضيف AppliesTo (CommissionAppliesTo) لتغطية كل أنواع الرسوم في SRS §6.2:
    //   ProjectContract  → 10%  (5% للـ Pro، 5% للـ TopRated حسب SubscriptionPlan / FreelancerLevel)
    //   GigOrder         → 15%  (12% Basic، 10% Pro/TopRated)
    //   ProjectPosting   → 5%   FixedAmount=0 + PercentageRate=5 (من BudgetMin) — SubscriptionPlan يحكم الإعفاء
    //   Withdrawal       → FixedAmount=0.50 + PercentageRate=1  (تُطبَّق على كل سحب)
    public class CommissionRule : BaseEntity
    {
        public string RuleType { get; set; } = null!;
        // v5.2: نوع العملية التي تنطبق عليها القاعدة
        public CommissionAppliesTo AppliesTo { get; set; }
        public SubscriptionPlan? SubscriptionPlan { get; set; }
        public FreelancerLevel? FreelancerLevel { get; set; }
        public decimal PercentageRate { get; set; }
        public decimal FixedAmount { get; set; }
        // v5.2: نطاق الأرباح التراكمية للقواعد المتدرّجة (Tiered Commissions — مستقبلاً)
        // null = تنطبق على أي مبلغ
        public decimal? MinEarningsThreshold { get; set; }
        public decimal? MaxEarningsThreshold { get; set; }
        public bool IsActive { get; set; } = true;
    }

    // ─── SystemConnectSetting ────────────────────────────────
    public class SystemConnectSetting : BaseEntity
    {
        public string SettingKey { get; set; } = null!;
        public string SettingValue { get; set; } = null!;
        public string DataType { get; set; } = null!;
        public string? Description { get; set; }
        public string? LastUpdatedByUserId { get; set; }   // ⚠️ intentional string

        public AppUser? LastUpdatedBy { get; set; }
    }

    // ─── PlatformSetting ─────────────────────────────────────
    public class PlatformSetting : BaseEntity
    {
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string? Description { get; set; }
        public string? UpdatedByUserId { get; set; }   // ⚠️ intentional string

        public AppUser? UpdatedBy { get; set; }
    }

    // ─── AuditLog ────────────────────────────────────────────
    // ⚠️ مش بترث من BaseEntity — Append-Only, Immutable
    //    IsDeleted + UpdatedAt مش منطقيين لـ audit logs
    public class AuditLog
    {
        public long Id { get; set; }   // BIGINT — append-only
        public string AdminUserId { get; set; } = null!;   // ⚠️ intentional string
        public string Action { get; set; } = null!;
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public string? OldValues { get; set; }   // JSON snapshot قبل التعديل
        public string? NewValues { get; set; }   // JSON snapshot بعد التعديل
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public AppUser AdminUser { get; set; } = null!;
    }
}


// ════════════════════════════════════════════════════════════
// [15] EF CORE CONFIGURATION — OnModelCreating (v5.0)
// ════════════════════════════════════════════════════════════

namespace FreelanceHub.Infrastructure.Persistence
{
    using FreelanceHub.Domain.Entities;
    using Microsoft.EntityFrameworkCore;

    public class FreelanceHubDbContext : DbContext
    {
        public FreelanceHubDbContext(DbContextOptions<FreelanceHubDbContext> options)
            : base(options) { }

        // ── DbSets ───────────────────────────────────────────────────────
        // [4] Profiles
        public DbSet<FreelancerProfile> FreelancerProfiles { get; set; }
        public DbSet<ClientProfile> ClientProfiles { get; set; }
        public DbSet<FreelancerExperience> FreelancerExperiences { get; set; }
        public DbSet<FreelancerCertification> FreelancerCertifications { get; set; }
        // [5] Skills
        public DbSet<FreelancerSkill> FreelancerSkills { get; set; }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }
        public DbSet<PortfolioAttachment> PortfolioAttachments { get; set; }
        public DbSet<SkillTestResult> SkillTestResults { get; set; }
        // [6] Gigs
        public DbSet<GigService> GigServices { get; set; }
        public DbSet<GigPackage> GigPackages { get; set; }
        public DbSet<GigAddon> GigAddons { get; set; }
        public DbSet<GigImage> GigImages { get; set; }
        public DbSet<GigTag> GigTags { get; set; }
        public DbSet<GigFaq> GigFaqs { get; set; }
        // [7] Projects
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectSkill> ProjectSkills { get; set; }
        public DbSet<ProjectAttachment> ProjectAttachments { get; set; }
        public DbSet<Proposal> Proposals { get; set; }
        public DbSet<ProposalAttachment> ProposalAttachments { get; set; }
        public DbSet<CounterOffer> CounterOffers { get; set; }
        // [8] Contracts
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Milestone> Milestones { get; set; }
        public DbSet<ContractEscrow> ContractEscrows { get; set; }
        public DbSet<MilestoneEscrow> MilestoneEscrows { get; set; }
        // [9] Orders
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderAddon> OrderAddons { get; set; }
        public DbSet<OrderEscrow> OrderEscrows { get; set; }
        public DbSet<OrderDelivery> OrderDeliveries { get; set; }
        public DbSet<MilestoneDelivery> MilestoneDeliveries { get; set; }
        // v5.2: DeliveryFile حُذف — استُبدل بكيانَين منفصلَين
        public DbSet<OrderDeliveryFile> OrderDeliveryFiles { get; set; }
        public DbSet<MilestoneDeliveryFile> MilestoneDeliveryFiles { get; set; }
        // [10] Financial
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<ConnectBalance> ConnectBalances { get; set; }
        public DbSet<ConnectTransaction> ConnectTransactions { get; set; }
        public DbSet<ConnectPurchase> ConnectPurchases { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<OrderInvoice> OrderInvoices { get; set; }
        public DbSet<ContractInvoice> ContractInvoices { get; set; }
        public DbSet<SubscriptionInvoice> SubscriptionInvoices { get; set; }
        public DbSet<ConnectPurchaseInvoice> ConnectPurchaseInvoices { get; set; }
        // [11] Communication
        public DbSet<MessageThread> MessageThreads { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageAttachment> MessageAttachments { get; set; }
        public DbSet<MessageReaction> MessageReactions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationSetting> NotificationSettings { get; set; }
        // [12] Reviews & Disputes
        public DbSet<ContractReview> ContractReviews { get; set; }
        public DbSet<OrderReview> OrderReviews { get; set; }
        public DbSet<ContractDispute> ContractDisputes { get; set; }
        public DbSet<OrderDispute> OrderDisputes { get; set; }
        public DbSet<MilestoneDispute> MilestoneDisputes { get; set; }
        // v5.2: DisputeEvidence حُذف — استُبدل بثلاثة كيانات منفصلة
        public DbSet<ContractDisputeEvidence> ContractDisputeEvidences { get; set; }
        public DbSet<OrderDisputeEvidence> OrderDisputeEvidences { get; set; }
        public DbSet<MilestoneDisputeEvidence> MilestoneDisputeEvidences { get; set; }
        public DbSet<Report> Reports { get; set; }
        // [13] Search & Ranking
        public DbSet<SearchRankingWeight> SearchRankingWeights { get; set; }
        public DbSet<FreelancerProfileRankingLog> FreelancerProfileRankingLogs { get; set; }
        public DbSet<GigServiceRankingLog> GigServiceRankingLogs { get; set; }
        public DbSet<FreelancerProfileFraudAlert> FreelancerProfileFraudAlerts { get; set; }
        public DbSet<GigServiceFraudAlert> GigServiceFraudAlerts { get; set; }
        // [14] Admin
        public DbSet<Category> Categories { get; set; }
        public DbSet<SkillTest> SkillTests { get; set; }
        public DbSet<IdentityVerification> IdentityVerifications { get; set; }
        public DbSet<ContentReviewQueue> ContentReviewQueues { get; set; }
        public DbSet<CommissionRule> CommissionRules { get; set; }
        public DbSet<SystemConnectSetting> SystemConnectSettings { get; set; }
        public DbSet<PlatformSetting> PlatformSettings { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ════════════════════════════════════════════════
            // [8] CONTRACTS — Escrow (One-to-One, مالي/حساس)
            // ════════════════════════════════════════════════

            // ContractEscrow ↔ Contract (1:1)
            modelBuilder.Entity<ContractEscrow>(e =>
            {
                e.HasOne(ce => ce.Contract)
                 .WithOne(c => c.Escrow)
                 .HasForeignKey<ContractEscrow>(ce => ce.ContractId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي — لا تحذف تلقائيًا

                // Optimistic concurrency
                e.Property(ce => ce.RowVersion).IsRowVersion();
            });

            // MilestoneEscrow ↔ Milestone (1:1)
            modelBuilder.Entity<MilestoneEscrow>(e =>
            {
                e.HasOne(me => me.Milestone)
                 .WithOne(m => m.Escrow)
                 .HasForeignKey<MilestoneEscrow>(me => me.MilestoneId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي

                // Optimistic concurrency
                e.Property(me => me.RowVersion).IsRowVersion();
            });

            // ════════════════════════════════════════════════
            // [9] ORDERS — Escrow + Deliveries
            // ════════════════════════════════════════════════

            // OrderEscrow ↔ Order (1:1)
            modelBuilder.Entity<OrderEscrow>(e =>
            {
                e.HasOne(oe => oe.Order)
                 .WithOne(o => o.Escrow)
                 .HasForeignKey<OrderEscrow>(oe => oe.OrderId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي

                // Optimistic concurrency
                e.Property(oe => oe.RowVersion).IsRowVersion();
            });

            // OrderDelivery ↔ Order (1:N)
            modelBuilder.Entity<OrderDelivery>(e =>
            {
                e.HasOne(od => od.Order)
                 .WithMany(o => o.Deliveries)
                 .HasForeignKey(od => od.OrderId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(od => od.FreelancerProfile)
                 .WithMany(fp => fp.OrderDeliveries)
                 .HasForeignKey(od => od.FreelancerProfileId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // MilestoneDelivery ↔ Milestone (1:N)
            modelBuilder.Entity<MilestoneDelivery>(e =>
            {
                e.HasOne(md => md.Milestone)
                 .WithMany(m => m.Deliveries)
                 .HasForeignKey(md => md.MilestoneId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(md => md.FreelancerProfile)
                 .WithMany(fp => fp.MilestoneDeliveries)
                 .HasForeignKey(md => md.FreelancerProfileId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // OrderDeliveryFile ↔ OrderDelivery (1:N) — v5.2: FK إجباري بدل nullable
            modelBuilder.Entity<OrderDeliveryFile>(e =>
            {
                e.HasOne(f => f.OrderDelivery)
                 .WithMany(od => od.Files)
                 .HasForeignKey(f => f.OrderDeliveryId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // MilestoneDeliveryFile ↔ MilestoneDelivery (1:N) — v5.2: FK إجباري بدل nullable
            modelBuilder.Entity<MilestoneDeliveryFile>(e =>
            {
                e.HasOne(f => f.MilestoneDelivery)
                 .WithMany(md => md.Files)
                 .HasForeignKey(f => f.MilestoneDeliveryId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ════════════════════════════════════════════════
            // [10] FINANCIAL — Invoices (مالي/حساس)
            // ════════════════════════════════════════════════

            // OrderInvoice ↔ Order (1:1)
            modelBuilder.Entity<OrderInvoice>(e =>
            {
                e.HasOne(oi => oi.Order)
                 .WithOne(o => o.Invoice)
                 .HasForeignKey<OrderInvoice>(oi => oi.OrderId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي

                e.HasOne(oi => oi.User)
                 .WithMany(u => u.OrderInvoices)
                 .HasForeignKey(oi => oi.UserId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ContractInvoice ↔ Contract (1:1)
            modelBuilder.Entity<ContractInvoice>(e =>
            {
                e.HasOne(ci => ci.Contract)
                 .WithOne(c => c.Invoice)
                 .HasForeignKey<ContractInvoice>(ci => ci.ContractId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي

                e.HasOne(ci => ci.User)
                 .WithMany(u => u.ContractInvoices)
                 .HasForeignKey(ci => ci.UserId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // SubscriptionInvoice ↔ Subscription (1:N — كل دورة تجديد = فاتورة)
            modelBuilder.Entity<SubscriptionInvoice>(e =>
            {
                e.HasOne(si => si.Subscription)
                 .WithMany(s => s.Invoices)
                 .HasForeignKey(si => si.SubscriptionId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي

                e.HasOne(si => si.User)
                 .WithMany(u => u.SubscriptionInvoices)
                 .HasForeignKey(si => si.UserId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ConnectPurchaseInvoice ↔ ConnectPurchase (1:1)
            modelBuilder.Entity<ConnectPurchaseInvoice>(e =>
            {
                e.HasOne(cpi => cpi.ConnectPurchase)
                 .WithOne(cp => cp.Invoice)
                 .HasForeignKey<ConnectPurchaseInvoice>(cpi => cpi.ConnectPurchaseId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);   // ⚠️ مالي

                e.HasOne(cpi => cpi.User)
                 .WithMany(u => u.ConnectPurchaseInvoices)
                 .HasForeignKey(cpi => cpi.UserId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ════════════════════════════════════════════════
            // [12] REVIEWS
            // ════════════════════════════════════════════════

            // ContractReview ↔ Contract (1:N — كل طرف يقيّم = record منفصل)
            modelBuilder.Entity<ContractReview>(e =>
            {
                e.HasOne(cr => cr.Contract)
                 .WithMany(c => c.Reviews)
                 .HasForeignKey(cr => cr.ContractId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                // UniqueIndex: كل profile يقيّم مرة واحدة لكل contract (per direction)
                e.HasIndex(cr => new { cr.ContractId, cr.ReviewerProfileId, cr.ReviewerType })
                 .IsUnique()
                 .HasDatabaseName("UX_ContractReview_ReviewerPerContract");
            });

            // OrderReview ↔ Order (1:N)
            modelBuilder.Entity<OrderReview>(e =>
            {
                e.HasOne(or => or.Order)
                 .WithMany(o => o.Reviews)
                 .HasForeignKey(or => or.OrderId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                // UniqueIndex: كل profile يقيّم مرة واحدة لكل order (per direction)
                e.HasIndex(or => new { or.OrderId, or.ReviewerProfileId, or.ReviewerType })
                 .IsUnique()
                 .HasDatabaseName("UX_OrderReview_ReviewerPerOrder");
            });

            // ════════════════════════════════════════════════
            // [12] DISPUTES
            // ════════════════════════════════════════════════

            // ContractDispute ↔ Contract (1:N)
            modelBuilder.Entity<ContractDispute>(e =>
            {
                e.HasOne(cd => cd.Contract)
                 .WithMany(c => c.Disputes)
                 .HasForeignKey(cd => cd.ContractId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                // AdminUser — string FK ⚠️ intentional
                e.HasOne(cd => cd.AdminUser)
                 .WithMany()
                 .HasForeignKey(cd => cd.AdminUserId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // OrderDispute ↔ Order (1:N)
            modelBuilder.Entity<OrderDispute>(e =>
            {
                e.HasOne(od => od.Order)
                 .WithMany(o => o.Disputes)
                 .HasForeignKey(od => od.OrderId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                // AdminUser — string FK ⚠️ intentional
                e.HasOne(od => od.AdminUser)
                 .WithMany()
                 .HasForeignKey(od => od.AdminUserId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // MilestoneDispute ↔ Milestone (1:N)
            modelBuilder.Entity<MilestoneDispute>(e =>
            {
                e.HasOne(md => md.Milestone)
                 .WithMany(m => m.Disputes)
                 .HasForeignKey(md => md.MilestoneId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                // AdminUser — string FK ⚠️ intentional
                e.HasOne(md => md.AdminUser)
                 .WithMany()
                 .HasForeignKey(md => md.AdminUserId)
                 .IsRequired(false)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ContractDisputeEvidence ↔ ContractDispute (1:N) — v5.2: FK إجباري بدل nullable
            modelBuilder.Entity<ContractDisputeEvidence>(e =>
            {
                e.HasOne(ce => ce.ContractDispute)
                 .WithMany(cd => cd.Evidence)
                 .HasForeignKey(ce => ce.ContractDisputeId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // OrderDisputeEvidence ↔ OrderDispute (1:N) — v5.2: FK إجباري بدل nullable
            modelBuilder.Entity<OrderDisputeEvidence>(e =>
            {
                e.HasOne(oe => oe.OrderDispute)
                 .WithMany(od => od.Evidence)
                 .HasForeignKey(oe => oe.OrderDisputeId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // MilestoneDisputeEvidence ↔ MilestoneDispute (1:N) — v5.2: FK إجباري بدل nullable
            modelBuilder.Entity<MilestoneDisputeEvidence>(e =>
            {
                e.HasOne(me => me.MilestoneDispute)
                 .WithMany(md => md.Evidence)
                 .HasForeignKey(me => me.MilestoneDisputeId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ════════════════════════════════════════════════
            // [13] SEARCH & RANKING
            // ════════════════════════════════════════════════

            // FreelancerProfileRankingLog ↔ FreelancerProfile (1:N, BIGINT PK)
            modelBuilder.Entity<FreelancerProfileRankingLog>(e =>
            {
                e.HasOne(rl => rl.FreelancerProfile)
                 .WithMany(fp => fp.RankingLogs)
                 .HasForeignKey(rl => rl.FreelancerProfileId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // GigServiceRankingLog ↔ GigService (1:N, BIGINT PK)
            modelBuilder.Entity<GigServiceRankingLog>(e =>
            {
                e.HasOne(rl => rl.GigService)
                 .WithMany(gs => gs.RankingLogs)
                 .HasForeignKey(rl => rl.GigServiceId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // FreelancerProfileFraudAlert ↔ FreelancerProfile (1:N)
            modelBuilder.Entity<FreelancerProfileFraudAlert>(e =>
            {
                e.HasOne(fa => fa.FreelancerProfile)
                 .WithMany(fp => fp.FraudAlerts)
                 .HasForeignKey(fa => fa.FreelancerProfileId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // GigServiceFraudAlert ↔ GigService (1:N)
            modelBuilder.Entity<GigServiceFraudAlert>(e =>
            {
                e.HasOne(fa => fa.GigService)
                 .WithMany(gs => gs.FraudAlerts)
                 .HasForeignKey(fa => fa.GigServiceId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ════════════════════════════════════════════════
            // CONCURRENCY TOKENS — Wallet + ConnectBalance
            // ════════════════════════════════════════════════

            modelBuilder.Entity<Wallet>(e =>
                e.Property(w => w.RowVersion).IsRowVersion());

            modelBuilder.Entity<ConnectBalance>(e =>
                e.Property(cb => cb.RowVersion).IsRowVersion());

            // ════════════════════════════════════════════════
            // INDEXES — أهم الـ composite indexes للأداء
            // ════════════════════════════════════════════════

            // FreelancerProfile: البحث بالـ UserId + Slug
            modelBuilder.Entity<FreelancerProfile>(e =>
            {
                e.HasIndex(fp => fp.UserId).IsUnique()
                 .HasDatabaseName("UX_FreelancerProfile_UserId");
                e.HasIndex(fp => fp.ProfileSlug).IsUnique()
                 .HasDatabaseName("UX_FreelancerProfile_Slug");
                e.HasIndex(fp => fp.SearchScore)
                 .HasDatabaseName("IX_FreelancerProfile_SearchScore");
            });

            // ClientProfile: البحث بالـ UserId
            modelBuilder.Entity<ClientProfile>(e =>
                e.HasIndex(cp => cp.UserId).IsUnique()
                 .HasDatabaseName("UX_ClientProfile_UserId"));

            // GigService: البحث والـ ranking
            modelBuilder.Entity<GigService>(e =>
            {
                e.HasIndex(gs => new { gs.FreelancerProfileId, gs.Status })
                 .HasDatabaseName("IX_GigService_FreelancerStatus");
                e.HasIndex(gs => gs.SearchScore)
                 .HasDatabaseName("IX_GigService_SearchScore");
            });

            // Order: الأكثر استخدامًا في queries التشغيلية
            modelBuilder.Entity<Order>(e =>
            {
                e.HasIndex(o => new { o.FreelancerProfileId, o.Status })
                 .HasDatabaseName("IX_Order_FreelancerStatus");
                e.HasIndex(o => new { o.ClientProfileId, o.Status })
                 .HasDatabaseName("IX_Order_ClientStatus");
            });

            // Notification: queries الأكثر شيوعًا
            modelBuilder.Entity<Notification>(e =>
                e.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt })
                 .HasDatabaseName("IX_Notification_UserUnread"));

            // Message: queries داخل thread
            modelBuilder.Entity<Message>(e =>
                e.HasIndex(m => new { m.ThreadId, m.CreatedAt })
                 .HasDatabaseName("IX_Message_ThreadCreated"));
        }
    }
}


// ════════════════════════════════════════════════════════════
// ✅ DESIGN NOTES — مميزات تصميم v5.2
// ════════════════════════════════════════════════════════════
//
// ── إضافات v5.2 (فوق كل ما في v5.1) ────────────────────────
//
// 🔟+1  صفر nullable FKs polymorphic
//     DeliveryFile حُذف → OrderDeliveryFile + MilestoneDeliveryFile (FK إجباري في كلٍّ منهما)
//     DisputeEvidence حُذف → ContractDisputeEvidence + OrderDisputeEvidence + MilestoneDisputeEvidence
//     المكسب: Queries نظيفة، FK NOT NULL، مفيش CHECK constraints، Navigation صريح 100%
//
// 🔟+2  AutoApproveAt على Order + Milestone (§3.3 + §6.1)
//     يُعيَّن = DeliveredAt + 48h عند كل تسليم
//     Hangfire job واحد يسكان الحقل ويُحوِّل الحالة تلقائياً
//
// 🔟+3  AvailableForWithdrawalAt على WalletTransaction (§6.1)
//     يُعيَّن = ProcessedAt + N أيام (تُقرأ من PlatformSetting[WithdrawHoldDays])
//     null للأنواع غير القابلة للسحب (Debit / Commission / Refund / Withdrawal)
//
// 🔟+4  Project.PostingFeeAmount + PostingFeeStatus (§3.3 + §6.2)
//     يُسجَّل وقت النشر — يُستخدم في التقارير المالية ومعرفة مَن أُعفي من الرسوم
//
// 🔟+5  CommissionRule موسّعة (§6.2)
//     AppliesTo (CommissionAppliesTo) → يوضّح نوع العملية بدقة
//     MinEarningsThreshold / MaxEarningsThreshold → لدعم النسب المتدرّجة مستقبلاً
//
// 🔟+6  PlatformSettingKey enum (Type Safety)
//     يضمن عدم الخطأ الإملائي عند قراءة الإعدادات الحرجة من Application Layer
//     القيم الافتراضية موثّقة في تعريف الـ enum نفسه
//
// 🔟+7  CommissionAppliesTo enum
//     يوثّق كل أنواع الرسوم الواردة في SRS §6.2 صراحةً في الكود
//
// ── استثناء وحيد مبرر تبقّى ────────────────────────────────
//     Report → يبقى polymorphic (EntityType: Gig/Project/Message/Review/User)
//             لأن تنوع المرجع كبير جداً وإضافة جدول لكل نوع مبالغة غير مبررة
//
// ── نقاط v5.1 لا تزال سارية ────────────────────────────────
//     ① أمان DB: كل FK إجباري NOT NULL / ② Queries أبسط وأسرع /
//     ③ صيانة مستقلة لكل كيان / ④ Navigation صريح / ⑤ Type Safety كاملة /
//     ⑥ Migration واضح / ⑦ Optimistic Concurrency على كل الكيانات المالية /
//     ⑧ AdminUser على Disputes / ⑨ Unique Indexes على Reviews / ⑩ Performance Indexes
// ════════════════════════════════════════════════════════════
