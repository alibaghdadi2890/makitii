using Microsoft.EntityFrameworkCore;
using Makitii.Domain.Entities;
using Makitii.Domain.Common;

namespace Makitii.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryProperty> CategoryProperties { get; set; }
        public DbSet<Ad> Ads { get; set; }
        public DbSet<AdImage> AdImages { get; set; }
        public DbSet<AdProperty> AdProperties { get; set; }
        public DbSet<AnonymousSession> AnonymousSessions { get; set; }
        public DbSet<AnonymousActivity> AnonymousActivities { get; set; }
        public DbSet<AnonymousInterest> AnonymousInterests { get; set; }
        public DbSet<PhoneVerificationToken> PhoneVerificationTokens { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<OrganizationRequest> OrganizationRequests { get; set; }
        public DbSet<OrganizationMember> OrganizationMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure table names (matching existing database schema)
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Category>().ToTable("categories");
            modelBuilder.Entity<CategoryProperty>().ToTable("category_properties");
            modelBuilder.Entity<Ad>().ToTable("ads");
            modelBuilder.Entity<AdImage>().ToTable("ad_images");
            modelBuilder.Entity<AdProperty>().ToTable("ad_properties");
            modelBuilder.Entity<AnonymousSession>().ToTable("anonymous_sessions");
            modelBuilder.Entity<AnonymousActivity>().ToTable("anonymous_activities");
            modelBuilder.Entity<AnonymousInterest>().ToTable("anonymous_interests");
            modelBuilder.Entity<PhoneVerificationToken>().ToTable("user_phone_verification_tokens");
            modelBuilder.Entity<Organization>().ToTable("organizations");
            modelBuilder.Entity<OrganizationRequest>().ToTable("organization_requests");
            modelBuilder.Entity<OrganizationMember>().ToTable("organization_members");

            // Apply configurations
            ApplyUserConfiguration(modelBuilder);
            ApplyCategoryConfiguration(modelBuilder);
            ApplyCategoryPropertyConfiguration(modelBuilder);
            ApplyAdConfiguration(modelBuilder);
            ApplyAdImageConfiguration(modelBuilder);
            ApplyAdPropertyConfiguration(modelBuilder);
            ApplyAnonymousSessionConfiguration(modelBuilder);
            ApplyAnonymousActivityConfiguration(modelBuilder);
            ApplyAnonymousInterestConfiguration(modelBuilder);
            ApplyPhoneVerificationTokenConfiguration(modelBuilder);
            ApplyOrganizationConfiguration(modelBuilder);
            ApplyOrganizationRequestConfiguration(modelBuilder);
            ApplyOrganizationMemberConfiguration(modelBuilder);

            // Configure soft delete query filter for all entities
            ApplySoftDeleteQueryFilters(modelBuilder);
        }

        private static void ApplyUserConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<User>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.KeycloakId)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("keycloak_id");

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("email");

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("first_name");

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("last_name");

            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("phone_number");

            entity.Property(e => e.Role)
                .HasColumnName("role")
                .HasConversion<int>();

            entity.Property(e => e.IsEmailConfirmed).HasColumnName("is_email_confirmed");
            entity.Property(e => e.EmailConfirmedAt).HasColumnName("email_confirmed_at");
            entity.Property(e => e.IsPhoneConfirmed).HasColumnName("is_phone_confirmed");
            entity.Property(e => e.PhoneConfirmedAt).HasColumnName("phone_confirmed_at");
            entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");

            entity.Property(e => e.ProfileImageUrl)
                .HasMaxLength(500)
                .HasColumnName("profile_image_url");

            entity.Property(e => e.Bio)
                .HasMaxLength(1000)
                .HasColumnName("bio");

            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");

            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasColumnName("country");

            entity.Property(e => e.IsActive).HasColumnName("is_active");

            // Deactivation fields
            entity.Property(e => e.DeactivatedAt).HasColumnName("deactivated_at");
            entity.Property(e => e.DeactivatedBy)
                .HasMaxLength(255)
                .HasColumnName("deactivated_by");
            entity.Property(e => e.DeactivationReason)
                .HasColumnName("deactivation_reason");

            // Base entity properties
            ConfigureBaseEntity<User>(entity);

            // Indexes
            entity.HasIndex(e => e.KeycloakId).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        }

        private static void ApplyCategoryConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Category>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");

            entity.Property(e => e.Slug)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("slug");

            entity.Property(e => e.IconUrl)
                .HasMaxLength(500)
                .HasColumnName("icon_url");

            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500)
                .HasColumnName("image_url");

            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsFeatured).HasColumnName("is_featured");
            entity.Property(e => e.ParentCategoryId).HasColumnName("parent_category_id");

            // Base entity properties
            ConfigureBaseEntity<Category>(entity);

            // Relationships
            entity.HasOne(e => e.ParentCategory)
                .WithMany(e => e.SubCategories)
                .HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.SubCategories)
                .WithOne(e => e.ParentCategory)
                .HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.CategoryProperties)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.ParentCategoryId);
        }

        private static void ApplyCategoryPropertyConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<CategoryProperty>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("display_name");

            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");

            entity.Property(e => e.PropertyType)
                .HasColumnName("property_type")
                .HasConversion<int>();

            entity.Property(e => e.IsRequired).HasColumnName("is_required");
            entity.Property(e => e.IsSearchable).HasColumnName("is_searchable");
            entity.Property(e => e.IsFilterable).HasColumnName("is_filterable");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");

            entity.Property(e => e.DefaultValue)
                .HasMaxLength(1000)
                .HasColumnName("default_value");

            entity.Property(e => e.ValidationRules)
                .HasMaxLength(2000)
                .HasColumnName("validation_rules");

            entity.Property(e => e.Options)
                .HasMaxLength(2000)
                .HasColumnName("options");

            entity.Property(e => e.MinLength).HasColumnName("min_length");
            entity.Property(e => e.MaxLength).HasColumnName("max_length");
            entity.Property(e => e.MinValue).HasColumnName("min_value");
            entity.Property(e => e.MaxValue).HasColumnName("max_value");

            entity.Property(e => e.Placeholder)
                .HasMaxLength(255)
                .HasColumnName("placeholder");

            entity.Property(e => e.HelpText)
                .HasMaxLength(500)
                .HasColumnName("help_text");

            entity.Property(e => e.IsActive).HasColumnName("is_active");

            // Base entity properties
            ConfigureBaseEntity<CategoryProperty>(entity);

            // Relationships
            entity.HasOne(e => e.Category)
                .WithMany(e => e.CategoryProperties)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.CategoryId);
        }

        private static void ApplyAdConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Ad>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("title");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(5000)
                .HasColumnName("description");

            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .HasColumnName("currency");

            entity.Property(e => e.IsPriceNegotiable).HasColumnName("is_price_negotiable");

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<int>();

            entity.Property(e => e.PublishedAt).HasColumnName("published_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.ViewsCount).HasColumnName("views_count");

            entity.Property(e => e.ContactPhone)
                .HasMaxLength(20)
                .HasColumnName("contact_phone");

            entity.Property(e => e.ContactEmail)
                .HasMaxLength(255)
                .HasColumnName("contact_email");

            entity.Property(e => e.Location)
                .HasMaxLength(255)
                .HasColumnName("location");

            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");

            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasColumnName("country");

            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.IsFeatured).HasColumnName("is_featured");
            entity.Property(e => e.FeaturedUntil).HasColumnName("featured_until");
            entity.Property(e => e.IsUrgent).HasColumnName("is_urgent");
            entity.Property(e => e.UrgentUntil).HasColumnName("urgent_until");

            entity.Property(e => e.RejectionReason)
                .HasMaxLength(500)
                .HasColumnName("rejection_reason");

            entity.Property(e => e.RejectedAt).HasColumnName("rejected_at");
            entity.Property(e => e.RejectedBy)
                .HasMaxLength(255)
                .HasColumnName("rejected_by");

            entity.Property(e => e.ApprovedAt).HasColumnName("approved_at");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(255)
                .HasColumnName("approved_by");

            entity.Property(e => e.Tags)
                .HasMaxLength(1000)
                .HasColumnName("tags");

            entity.Property(e => e.Slug)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("slug");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.OrganizationId).HasColumnName("organization_id");

            // Base entity properties
            ConfigureBaseEntity<Ad>(entity);

            // Relationships
            entity.HasOne(e => e.User)
                .WithMany(e => e.Ads)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                .WithMany(e => e.Ads)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Organization)
                .WithMany(e => e.Ads)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.OrganizationId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.PublishedAt);
        }

        private static void ApplyAdImageConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<AdImage>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.AdId).HasColumnName("ad_id");

            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("file_name");

            entity.Property(e => e.OriginalFileName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("original_file_name");

            entity.Property(e => e.ImageUrl)
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnName("image_url");

            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(500)
                .HasColumnName("thumbnail_url");

            entity.Property(e => e.AltText)
                .HasMaxLength(255)
                .HasColumnName("alt_text");

            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.IsPrimary).HasColumnName("is_primary");

            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.Width).HasColumnName("width");
            entity.Property(e => e.Height).HasColumnName("height");

            entity.Property(e => e.ContentType)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("content_type");

            // Base entity properties
            ConfigureBaseEntity<AdImage>(entity);

            // Relationships
            entity.HasOne(e => e.Ad)
                .WithMany(e => e.Images)
                .HasForeignKey(e => e.AdId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.AdId);
        }

        private static void ApplyAdPropertyConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<AdProperty>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.AdId).HasColumnName("ad_id");
            entity.Property(e => e.CategoryPropertyId).HasColumnName("category_property_id");

            entity.Property(e => e.Value)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnName("value");

            // Base entity properties
            ConfigureBaseEntity<AdProperty>(entity);

            // Relationships
            entity.HasOne(e => e.Ad)
                .WithMany(e => e.Properties)
                .HasForeignKey(e => e.AdId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.CategoryProperty)
                .WithMany(e => e.AdProperties)
                .HasForeignKey(e => e.CategoryPropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            entity.HasIndex(e => e.AdId);
            entity.HasIndex(e => e.CategoryPropertyId);
        }

        private static void ConfigureBaseEntity<T>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> entity) 
            where T : BaseEntity
        {
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.CreatedBy)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("created_by");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(255)
                .HasColumnName("updated_by");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.DeletedBy)
                .HasMaxLength(255)
                .HasColumnName("deleted_by");

            // Don't ignore domain events - they are handled by DomainEventInterceptor
        }

        private static void ApplyAnonymousSessionConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<AnonymousSession>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.SessionToken)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("session_token");

            entity.Property(e => e.IpAddress)
                .HasMaxLength(45)
                .HasColumnName("ip_address");

            entity.Property(e => e.UserAgent)
                .HasColumnName("user_agent");

            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasColumnName("country");

            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");

            entity.Property(e => e.Region)
                .HasMaxLength(100)
                .HasColumnName("region");

            entity.Property(e => e.LastActivityAt).HasColumnName("last_activity_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");

            // Base entity properties
            ConfigureBaseEntity<AnonymousSession>(entity);

            // Indexes
            entity.HasIndex(e => e.SessionToken).IsUnique();
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasIndex(e => e.LastActivityAt);
            entity.HasIndex(e => e.Country);
        }

        private static void ApplyAnonymousActivityConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<AnonymousActivity>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.AnonymousSessionId).HasColumnName("anonymous_session_id");

            entity.Property(e => e.ActivityType)
                .HasColumnName("activity_type")
                .HasConversion<int>();

            entity.Property(e => e.AdId).HasColumnName("ad_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");

            entity.Property(e => e.SearchQuery)
                .HasMaxLength(500)
                .HasColumnName("search_query");

            entity.Property(e => e.SearchFilters)
                .HasColumnName("search_filters")
                .HasColumnType("jsonb");

            entity.Property(e => e.DwellTimeSeconds).HasColumnName("dwell_time_seconds");

            entity.Property(e => e.ReferrerUrl)
                .HasMaxLength(1000)
                .HasColumnName("referrer_url");

            entity.Property(e => e.PageUrl)
                .HasMaxLength(1000)
                .HasColumnName("page_url");

            entity.Property(e => e.AdditionalData)
                .HasColumnName("additional_data")
                .HasColumnType("jsonb");

            // Base entity properties
            ConfigureBaseEntity<AnonymousActivity>(entity);

            // Relationships
            entity.HasOne(e => e.AnonymousSession)
                .WithMany(e => e.Activities)
                .HasForeignKey(e => e.AnonymousSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Ad)
                .WithMany()
                .HasForeignKey(e => e.AdId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            entity.HasIndex(e => e.AnonymousSessionId);
            entity.HasIndex(e => e.ActivityType);
            entity.HasIndex(e => e.AdId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.CreatedAt);
        }

        private static void ApplyAnonymousInterestConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<AnonymousInterest>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.AnonymousSessionId).HasColumnName("anonymous_session_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.InteractionCount).HasColumnName("interaction_count");
            entity.Property(e => e.InterestScore).HasColumnName("interest_score");
            entity.Property(e => e.LastInteractionAt).HasColumnName("last_interaction_at");

            // Base entity properties
            ConfigureBaseEntity<AnonymousInterest>(entity);

            // Relationships
            entity.HasOne(e => e.AnonymousSession)
                .WithMany(e => e.Interests)
                .HasForeignKey(e => e.AnonymousSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint
            entity.HasIndex(e => new { e.AnonymousSessionId, e.CategoryId }).IsUnique();

            // Indexes
            entity.HasIndex(e => e.AnonymousSessionId);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.InterestScore);
            entity.HasIndex(e => e.LastInteractionAt);
        }

        private static void ApplyPhoneVerificationTokenConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<PhoneVerificationToken>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("phone_number");

            entity.Property(e => e.VerificationCode)
                .IsRequired()
                .HasMaxLength(10)
                .HasColumnName("verification_code");

            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.VerifiedAt).HasColumnName("verified_at");
            entity.Property(e => e.IsVerified).HasColumnName("is_verified");
            entity.Property(e => e.Attempts).HasColumnName("attempts");
            entity.Property(e => e.MaxAttempts).HasColumnName("max_attempts");

            // Base entity properties
            ConfigureBaseEntity<PhoneVerificationToken>(entity);

            // Relationships
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.PhoneNumber);
            entity.HasIndex(e => e.VerificationCode);
            entity.HasIndex(e => e.ExpiresAt);
        }

        private static void ApplyOrganizationConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Organization>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnName("description");

            entity.Property(e => e.ContactPhone)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("contact_phone");

            entity.Property(e => e.LogoUrl)
                .HasMaxLength(500)
                .HasColumnName("logo_url");

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<int>();

            entity.Property(e => e.Website)
                .HasMaxLength(500)
                .HasColumnName("website");

            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasColumnName("address");

            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");

            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasColumnName("country");

            entity.Property(e => e.ContactEmail)
                .HasMaxLength(255)
                .HasColumnName("contact_email");

            entity.Property(e => e.ApprovedAt).HasColumnName("approved_at");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(255)
                .HasColumnName("approved_by");

            entity.Property(e => e.SuspendedAt).HasColumnName("suspended_at");
            entity.Property(e => e.SuspendedBy)
                .HasMaxLength(255)
                .HasColumnName("suspended_by");

            entity.Property(e => e.SuspensionReason)
                .HasColumnName("suspension_reason");

            // Base entity properties
            ConfigureBaseEntity<Organization>(entity);

            // Relationships
            entity.HasMany(e => e.Members)
                .WithOne(e => e.Organization)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Ads)
                .WithOne(e => e.Organization)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.City);
            entity.HasIndex(e => e.Country);
        }

        private static void ApplyOrganizationRequestConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<OrganizationRequest>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.Property(e => e.OrganizationName)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("organization_name");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(2000)
                .HasColumnName("description");

            entity.Property(e => e.ContactPhone)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("contact_phone");

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasConversion<int>();

            entity.Property(e => e.Comments)
                .HasMaxLength(1000)
                .HasColumnName("comments");

            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedBy)
                .HasMaxLength(255)
                .HasColumnName("reviewed_by");

            entity.Property(e => e.RejectionReason)
                .HasMaxLength(1000)
                .HasColumnName("rejection_reason");

            entity.Property(e => e.ApprovedOrganizationId).HasColumnName("approved_organization_id");

            // Base entity properties
            ConfigureBaseEntity<OrganizationRequest>(entity);

            // Relationships
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ApprovedOrganization)
                .WithMany()
                .HasForeignKey(e => e.ApprovedOrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.OrganizationName);
        }

        private static void ApplyOrganizationMemberConfiguration(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<OrganizationMember>();

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.OrganizationId).HasColumnName("organization_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.Property(e => e.Role)
                .HasColumnName("role")
                .HasConversion<int>();

            entity.Property(e => e.JoinedAt).HasColumnName("joined_at");

            entity.Property(e => e.InvitedBy)
                .HasMaxLength(255)
                .HasColumnName("invited_by");

            entity.Property(e => e.InvitedAt).HasColumnName("invited_at");
            entity.Property(e => e.IsActive).HasColumnName("is_active");

            // Base entity properties
            ConfigureBaseEntity<OrganizationMember>(entity);

            // Relationships
            entity.HasOne(e => e.Organization)
                .WithMany(e => e.Members)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint - one membership per user per organization
            entity.HasIndex(e => new { e.OrganizationId, e.UserId })
                .IsUnique()
                .HasFilter("NOT is_deleted");

            // Indexes
            entity.HasIndex(e => e.OrganizationId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Role);
        }

        private static void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Category>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<CategoryProperty>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Ad>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AdImage>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AdProperty>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AnonymousSession>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AnonymousActivity>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AnonymousInterest>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<PhoneVerificationToken>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Organization>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<OrganizationRequest>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<OrganizationMember>().HasQueryFilter(e => !e.IsDeleted);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            UpdateAuditFields();
            return base.SaveChanges();
        }

        private void UpdateAuditFields()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();
            var utcNow = DateTimeUtility.UtcNow;

            foreach (var entry in entries)
            {
                // Validate existing DateTime properties to ensure UTC
                ValidateEntityDateTimeProperties(entry.Entity);

                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = utcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = utcNow;
                        break;
                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAt = utcNow;
                        break;
                }
            }
        }

        private void ValidateEntityDateTimeProperties(BaseEntity entity)
        {
            // Validate common BaseEntity DateTime properties
            if (entity.CreatedAt.Kind == DateTimeKind.Unspecified)
            {
                entity.CreatedAt = DateTimeUtility.EnsureUtc(entity.CreatedAt);
            }

            if (entity.UpdatedAt.HasValue && entity.UpdatedAt.Value.Kind == DateTimeKind.Unspecified)
            {
                entity.UpdatedAt = DateTimeUtility.EnsureUtc(entity.UpdatedAt.Value);
            }

            if (entity.DeletedAt.HasValue && entity.DeletedAt.Value.Kind == DateTimeKind.Unspecified)
            {
                entity.DeletedAt = DateTimeUtility.EnsureUtc(entity.DeletedAt.Value);
            }

            // Handle entity-specific DateTime properties
            switch (entity)
            {
                case Ad ad:
                    if (ad.PublishedAt.HasValue && ad.PublishedAt.Value.Kind == DateTimeKind.Unspecified)
                        ad.PublishedAt = DateTimeUtility.EnsureUtc(ad.PublishedAt.Value);
                    if (ad.ExpiresAt.HasValue && ad.ExpiresAt.Value.Kind == DateTimeKind.Unspecified)
                        ad.ExpiresAt = DateTimeUtility.EnsureUtc(ad.ExpiresAt.Value);
                    if (ad.FeaturedUntil.HasValue && ad.FeaturedUntil.Value.Kind == DateTimeKind.Unspecified)
                        ad.FeaturedUntil = DateTimeUtility.EnsureUtc(ad.FeaturedUntil.Value);
                    if (ad.UrgentUntil.HasValue && ad.UrgentUntil.Value.Kind == DateTimeKind.Unspecified)
                        ad.UrgentUntil = DateTimeUtility.EnsureUtc(ad.UrgentUntil.Value);
                    break;

                case User user:
                    if (user.LastLoginAt.HasValue && user.LastLoginAt.Value.Kind == DateTimeKind.Unspecified)
                        user.LastLoginAt = DateTimeUtility.EnsureUtc(user.LastLoginAt.Value);
                    if (user.DeactivatedAt.HasValue && user.DeactivatedAt.Value.Kind == DateTimeKind.Unspecified)
                        user.DeactivatedAt = DateTimeUtility.EnsureUtc(user.DeactivatedAt.Value);
                    break;

                case PhoneVerificationToken token:
                    if (token.ExpiresAt.Kind == DateTimeKind.Unspecified)
                        token.ExpiresAt = DateTimeUtility.EnsureUtc(token.ExpiresAt);
                    break;

                case AnonymousSession session:
                    if (session.ExpiresAt.HasValue && session.ExpiresAt.Value.Kind == DateTimeKind.Unspecified)
                        session.ExpiresAt = DateTimeUtility.EnsureUtc(session.ExpiresAt.Value);
                    break;

                case Organization organization:
                    if (organization.ApprovedAt.HasValue && organization.ApprovedAt.Value.Kind == DateTimeKind.Unspecified)
                        organization.ApprovedAt = DateTimeUtility.EnsureUtc(organization.ApprovedAt.Value);
                    if (organization.SuspendedAt.HasValue && organization.SuspendedAt.Value.Kind == DateTimeKind.Unspecified)
                        organization.SuspendedAt = DateTimeUtility.EnsureUtc(organization.SuspendedAt.Value);
                    break;

                case OrganizationRequest orgRequest:
                    if (orgRequest.ReviewedAt.HasValue && orgRequest.ReviewedAt.Value.Kind == DateTimeKind.Unspecified)
                        orgRequest.ReviewedAt = DateTimeUtility.EnsureUtc(orgRequest.ReviewedAt.Value);
                    break;

                case OrganizationMember member:
                    if (member.JoinedAt.Kind == DateTimeKind.Unspecified)
                        member.JoinedAt = DateTimeUtility.EnsureUtc(member.JoinedAt);
                    if (member.InvitedAt.HasValue && member.InvitedAt.Value.Kind == DateTimeKind.Unspecified)
                        member.InvitedAt = DateTimeUtility.EnsureUtc(member.InvitedAt.Value);
                    break;
            }
        }
    }
}