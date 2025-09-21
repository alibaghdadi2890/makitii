# Organization Feature Implementation Tasks

## Overview
Implementation of organization support in Makitii with two creation flows:
1. User request to become organization → Admin approval → Organization setup
2. Admin direct organization creation with optional user linking

## Phase 1: Core Backend Infrastructure

### 1.1 Domain Layer - New Entities
- [x] Create `src/Core/Makitii.Domain/Entities/Organization.cs`
  - Properties: Id, Name, Description, ContactPhone, LogoUrl, Status, CreatedAt, etc.
  - Navigation: Members collection, Ads collection
- [x] Create `src/Core/Makitii.Domain/Entities/OrganizationRequest.cs`
  - Properties: Id, UserId, OrganizationName, Description, ContactPhone, Status, etc.
- [x] Create `src/Core/Makitii.Domain/Entities/OrganizationMember.cs`
  - Properties: Id, OrganizationId, UserId, Role, JoinedAt, etc.

### 1.2 Domain Layer - Enums
- [x] Create `src/Core/Makitii.Domain/Enums/OrganizationStatus.cs`
  - Values: Draft, PendingApproval, Active, Suspended, Inactive
- [x] Create `src/Core/Makitii.Domain/Enums/OrganizationRequestStatus.cs`
  - Values: Pending, Approved, Rejected
- [x] Create `src/Core/Makitii.Domain/Enums/OrganizationMemberRole.cs`
  - Values: Owner, Admin, Member

### 1.3 Domain Layer - Events
- [x] Create `src/Core/Makitii.Domain/Events/OrganizationCreatedEvent.cs`
- [x] Create `src/Core/Makitii.Domain/Events/OrganizationRequestSubmittedEvent.cs`
- [x] Create `src/Core/Makitii.Domain/Events/OrganizationRequestApprovedEvent.cs`
- [x] Create `src/Core/Makitii.Domain/Events/OrganizationMemberAddedEvent.cs`

### 1.4 Modify Existing Domain Entities
- [x] Modify `src/Core/Makitii.Domain/Entities/Ad.cs`
  - Add `OrganizationId` property (nullable Guid)
  - Add `Organization` navigation property

### 1.5 Database Schema
- [x] Create `src/Infrastructure/Makitii.Database.Migrations/Schema/0007-add_organizations.sql`
  - Create `organizations` table
  - Create `organization_requests` table  
  - Create `organization_members` table
  - Add `organization_id` column to `ads` table
  - Add necessary indexes and foreign keys

## Phase 2: Application Layer Foundation

### 2.1 Repository Interfaces
- [x] Create `src/Core/Makitii.Application/Common/Interfaces/IOrganizationRepository.cs`
  - Include methods for managing organizations AND members
- [x] Create `src/Core/Makitii.Application/Common/Interfaces/IOrganizationRequestRepository.cs`

### 2.2 Repository Implementations  
- [x] Create `src/Infrastructure/Makitii.Infrastructure/Data/Repositories/OrganizationRepository.cs`
  - Implement organization CRUD
  - Implement member management within same repository
- [x] Create `src/Infrastructure/Makitii.Infrastructure/Data/Repositories/OrganizationRequestRepository.cs`

### 2.3 Application DTOs
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/OrganizationDto.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/OrganizationMemberDto.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/CreateOrganizationRequest.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/UpdateOrganizationRequest.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/OrganizationRequestDto.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/CreateOrganizationRequestRequest.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/DTOs/AddMemberRequest.cs`

### 2.4 Validators
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Validators/CreateOrganizationRequestValidator.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Validators/UpdateOrganizationRequestValidator.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Validators/CreateOrganizationRequestRequestValidator.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Validators/AddMemberRequestValidator.cs`

### 2.5 Mapping Extensions
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Mapping/OrganizationMapper.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Mapping/OrganizationRequestMapper.cs`

### 2.6 Service Interfaces
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Services/IOrganizationService.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Services/IOrganizationRequestService.cs`

### 2.7 Service Implementations
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Services/OrganizationService.cs`
  - CRUD operations for organizations
  - Member management methods
  - Logo upload handling using existing image upload system
- [x] Create `src/Core/Makitii.Application/Features/Organizations/Services/OrganizationRequestService.cs`
  - Request submission
  - Admin approval workflow
  - Request status management

### 2.8 Event Handlers
- [x] Create `src/Core/Makitii.Application/Features/Organizations/EventHandlers/OrganizationCreatedEventHandler.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/EventHandlers/OrganizationRequestSubmittedEventHandler.cs`
- [x] Create `src/Core/Makitii.Application/Features/Organizations/EventHandlers/OrganizationRequestApprovedEventHandler.cs`

## Phase 3: Admin API Implementation

### 3.1 Admin API Module
- [x] Create `src/Presentation/Makitii.Admin.API/Features/Organizations/OrganizationsAdminModule.cs`
  - GET /admin/organizations - List organizations
  - POST /admin/organizations - Create organization directly
  - GET /admin/organizations/{id} - Get organization details
  - PUT /admin/organizations/{id} - Update organization
  - DELETE /admin/organizations/{id} - Delete organization
  - POST /admin/organizations/{id}/members - Add member
  - PUT /admin/organizations/{id}/members/{userId} - Update member role
  - DELETE /admin/organizations/{id}/members/{userId} - Remove member

### 3.2 Organization Requests Admin API
- [x] Create `src/Presentation/Makitii.Admin.API/Features/Organizations/OrganizationRequestsAdminModule.cs`
  - GET /admin/organization-requests - List pending requests
  - GET /admin/organization-requests/{id} - Get request details
  - PUT /admin/organization-requests/{id}/approve - Approve request
  - PUT /admin/organization-requests/{id}/reject - Reject request

## Phase 4: User API Implementation

### 4.1 User API Module
- [x] Create `src/Presentation/Makitii.User.API/Features/Organizations/OrganizationsModule.cs`
  - GET /api/organizations/{id} - Public organization profile
  - GET /api/organizations/{id}/ads - Organization's ads
  - POST /api/organizations/requests - Submit request to become organization
  - GET /api/organizations/my-request - Get user's organization request status

### 4.2 Organization Member Management (User API)
- [x] Add organization member endpoints to User API
  - GET /api/organizations/my-organizations - User's organization memberships
  - GET /api/organizations/{id}/members - Organization members (if user is member)

## Phase 5: Ad System Integration

### 5.1 Modify Ad Services
- [x] Update `src/Core/Makitii.Application/Features/Ads/Services/IAdService.cs`
  - Add methods for organization context
- [x] Update `src/Core/Makitii.Application/Features/Ads/Services/AdService.cs`
  - Support organization ad creation
  - Include organization data in ad responses

### 5.2 Update Ad DTOs
- [x] Modify `src/Core/Makitii.Application/Features/Ads/DTOs/AdDto.cs`
  - Add organization information fields
- [x] Modify `src/Core/Makitii.Application/Features/Ads/DTOs/CreateAdRequest.cs`
  - Add optional organization context for admin

### 5.3 Update Ad Repository
- [x] Modify `src/Infrastructure/Makitii.Infrastructure/Data/Repositories/AdRepository.cs`
  - Include organization data in queries
  - Add organization filtering methods

### 5.4 Admin Ad Creation with Organization
- [ ] Update `src/Presentation/Makitii.Admin.API/Features/Ads/AdsAdminModule.cs`
  - Support organization context in ad creation
  - Auto-approve organization ads

## Phase 6: Frontend Type Definitions

### 6.1 API Types
- [x] Update `src/types/api.ts`
  - Add Organization interface
  - Add OrganizationRequest interface  
  - Add OrganizationMember interface
  - Extend Ad interface with optional organization data

### 6.2 Form Validation Schemas
- [ ] Create `src/lib/validations/organization.ts`
  - Organization creation validation
  - Organization request validation
  - Member management validation

## Phase 7: Frontend API Client

### 7.1 API Client Extensions
- [x] Update `src/lib/api-client.ts`
  - Add organization CRUD methods
  - Add organization request methods
  - Add organization member management methods
  - Update ad methods to support organization context

### 7.2 Custom Hooks
- [x] Create `src/hooks/use-organizations.ts`
  - Organization data fetching and management
- [x] Create `src/hooks/use-organization-requests.ts`
  - Organization request management (combined with use-organizations.ts)
- [x] Create `src/hooks/use-admin-organizations.ts`
  - Admin-specific organization operations

## Phase 8: Frontend Components

### 8.1 Organization Display Components
- [x] Create `src/components/organizations/OrganizationProfile.tsx`
  - Public organization profile display
- [x] Create `src/components/ads/organization-badge.tsx`
  - Organization summary badge (for ads)
- [x] Create `src/components/organizations/OrganizationMemberList.tsx`
  - Display organization members

### 8.2 Organization Management Components
- [x] Create `src/components/organizations/OrganizationForm.tsx`
  - Create/edit organization form
- [x] Create `src/components/forms/organization-request-form.tsx`
  - User request to become organization
- [x] Create `src/components/organizations/MemberManagement.tsx`
  - Add/remove/update organization members

### 8.3 Update Existing Ad Components
- [x] Modify `src/components/ads/ad-card.tsx`
  - Display organization logo when present
  - Link to organization profile
- [x] Modify `src/app/ads/[slug]/page.tsx` (AdDetails)
  - Show organization information section
- [ ] Modify `src/components/forms/AdForm.tsx`
  - Support organization context selection (admin only)

## Phase 9: Frontend Pages

### 9.1 Public Organization Pages
- [x] Create `src/app/organizations/[id]/page.tsx`
  - Public organization profile with ads listing

### 9.2 User Dashboard Pages
- [x] Create `src/app/dashboard/become-organization/page.tsx`
  - Organization request submission form
- [x] Create `src/app/dashboard/organization/page.tsx`
  - Organization management (for organization members)

### 9.3 Admin Pages
- [x] Create `src/app/admin/organizations/page.tsx`
  - List and manage organizations
- [x] Create `src/app/admin/organizations/new/page.tsx`
  - Create organization directly
- [x] Create `src/app/admin/organizations/[id]/page.tsx`
  - Organization details and member management
- [x] Create `src/app/admin/organization-requests/page.tsx`
  - Manage organization requests

## Phase 10: Authorization & Security

### 10.1 Authorization Policies
- [x] Create organization-specific authorization requirements
  - OrganizationMembershipRequirement for member-only access
  - OrganizationAdminRequirement for admin/owner operations
- [x] Update existing policies to support organization context
  - Manual membership checks without new role creation
- [x] Add organization member role-based permissions
  - Authorization handlers with manual database checks

### 10.2 API Security
- [x] Ensure proper authorization on all organization endpoints
  - Service-layer authorization using CheckOrganizationMembershipAsync
  - Service-layer admin authorization using CheckOrganizationAdminAsync
- [x] Validate organization membership for member operations
  - GetMembersAsync, AddMemberAsync, UpdateMemberRoleAsync, RemoveMemberAsync protected
- [x] Secure organization ad creation to admin/organization members only
  - CreateAdAsync validates organization membership when OrganizationId specified

## Phase 11: Integration & Testing

### 11.1 Service Registration
- [x] Register new services in DI containers (both APIs)
- [ ] Register new repositories
- [ ] Register event handlers

### 11.2 Database Migration
- [ ] Run database migration to create organization tables
- [ ] Verify all indexes and constraints are properly created

### 11.3 Testing
- [ ] Test admin organization creation flow
- [ ] Test user organization request flow
- [ ] Test organization ad creation
- [ ] Test organization profile display
- [ ] Test member management functionality

## Phase 12: Final Integration Points

### 12.1 Navigation Updates
- [x] Add organization links to main navigation
- [x] Add "Become Organization" button to user dashboard
- [x] Add organization management to admin sidebar

### 12.2 Logo Upload Integration
- [x] Integrate organization logo upload with existing image upload system
- [x] Handle logo display in various components
- [x] Support logo updates in organization management

### 12.3 Search & Filtering
- [x] Add organization context to ad search/filtering
- [ ] Enable searching for organizations (deferred - requires separate search system)
- [x] Add organization-specific ad filters

## Success Criteria
- [ ] Users can submit requests to become organizations
- [ ] Admins can approve/reject organization requests
- [ ] Admins can create organizations directly
- [ ] Organizations can be linked to multiple users
- [ ] Only admins can create ads on behalf of organizations initially
- [ ] Organization ads are auto-approved upon creation
- [ ] Users can view organization profiles and associated ads
- [ ] Organization logos are displayed in ad listings and details
- [ ] All existing functionality remains unaffected

## Implementation Notes
- Use existing `AdStatus` enum for organization ads
- Manage organization members within OrganizationRepository
- Leverage existing image upload system for organization logos
- Follow existing Clean Architecture patterns
- Use Result<T> pattern for all service operations
- Follow existing Carter module patterns for API endpoints