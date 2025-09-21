'use client';

import { useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { Building2, Users, Edit, Trash2, ArrowLeft, Plus } from 'lucide-react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Spinner } from '@/components/ui/spinner';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { OrganizationForm } from '@/components/organizations/organization-form';
import { MemberManagement } from '@/components/organizations/member-management';
import { useAdminOrganization, useAdminUpdateOrganization, useAdminDeleteOrganization } from '@/hooks/use-admin-organizations';
import { formatDate } from '@/utils/format';
import { getImageUrl } from '@/utils/image';
import type { UpdateOrganizationRequest } from '@/types';

export default function AdminOrganizationDetailsPage() {
  const params = useParams();
  const router = useRouter();
  const organizationId = params.id as string;
  
  const [isEditing, setIsEditing] = useState(false);
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false);

  const { data: organization, isLoading, error } = useAdminOrganization(organizationId);
  const updateOrganizationMutation = useAdminUpdateOrganization();
  const deleteOrganizationMutation = useAdminDeleteOrganization();

  const handleUpdate = async (data: UpdateOrganizationRequest) => {
    try {
      await updateOrganizationMutation.mutateAsync({
        id: organizationId,
        data: data,
      });
      setIsEditing(false);
    } catch (error) {
      console.error('Error updating organization:', error);
    }
  };

  const handleDelete = async () => {
    if (!showDeleteConfirm) {
      setShowDeleteConfirm(true);
      return;
    }

    try {
      await deleteOrganizationMutation.mutateAsync(organizationId);
      router.push('/admin/organizations');
    } catch (error) {
      console.error('Error deleting organization:', error);
    }
  };

  const getStatusBadgeColor = (status: string) => {
    switch (status) {
      case 'Active':
        return 'bg-green-100 text-green-800';
      case 'PendingApproval':
        return 'bg-yellow-100 text-yellow-800';
      case 'Suspended':
        return 'bg-red-100 text-red-800';
      case 'Draft':
        return 'bg-gray-100 text-gray-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  if (isLoading) {
    return (
      <div className="flex justify-center items-center py-12">
        <Spinner size="lg" />
      </div>
    );
  }

  if (error || !organization) {
    return (
      <Alert variant="destructive">
        <AlertDescription>
          {error?.message || 'Organization not found'}
        </AlertDescription>
      </Alert>
    );
  }

  if (isEditing) {
    return (
      <div className="space-y-6">
        <div className="mb-6">
          <Button
            variant="ghost"
            onClick={() => setIsEditing(false)}
            className="mb-4"
          >
            <ArrowLeft className="w-4 h-4 mr-2" />
            Back to Details
          </Button>
          <h1 className="text-2xl font-bold text-gray-900">Edit Organization</h1>
          <p className="text-gray-600">Update organization information</p>
        </div>

        <OrganizationForm
          organization={organization}
          onSubmit={handleUpdate}
          onCancel={() => setIsEditing(false)}
          isLoading={updateOrganizationMutation.isPending}
          isAdmin={true}
        />

        {/* Error Display */}
        {updateOrganizationMutation.error && (
          <div className="mt-6 max-w-4xl mx-auto">
            <Alert variant="destructive">
              <AlertDescription>
                {updateOrganizationMutation.error.message || 'Failed to update organization'}
              </AlertDescription>
            </Alert>
          </div>
        )}
      </div>
    );
  }

  return (
    <div className="space-y-6">
        {/* Header */}
        <div className="flex items-center justify-between">
          <div className="flex items-center space-x-4">
            <Button
              variant="ghost"
              onClick={() => router.push('/admin/organizations')}
            >
              <ArrowLeft className="w-4 h-4 mr-2" />
              Back to Organizations
            </Button>
            
            <div className="flex items-center space-x-4">
              <div className="w-12 h-12">
                {organization.logoUrl ? (
                  <img
                    src={getImageUrl(organization.logoUrl) || ''}
                    alt={`${organization.name} logo`}
                    className="w-full h-full object-contain rounded border"
                  />
                ) : (
                  <div className="w-full h-full bg-gray-100 rounded border flex items-center justify-center">
                    <Building2 className="w-6 h-6 text-gray-400" />
                  </div>
                )}
              </div>
              <div>
                <h1 className="text-2xl font-bold text-gray-900 flex items-center space-x-3">
                  <span>{organization.name}</span>
                  <Badge className={`${getStatusBadgeColor(organization.status)}`}>
                    {organization.status}
                  </Badge>
                </h1>
                <p className="text-gray-600">{organization.description}</p>
              </div>
            </div>
          </div>

          <div className="flex items-center space-x-2">
            <Button
              variant="default"
              onClick={() => router.push(`/admin/organizations/${organizationId}/create-ad`)}
              disabled={organization.status !== 'Active'}
            >
              <Plus className="w-4 h-4 mr-2" />
              Create Ad
            </Button>
            <Button
              variant="outline"
              onClick={() => setIsEditing(true)}
            >
              <Edit className="w-4 h-4 mr-2" />
              Edit
            </Button>
            <Button
              variant="destructive"
              onClick={handleDelete}
              disabled={deleteOrganizationMutation.isPending}
            >
              {showDeleteConfirm ? (
                deleteOrganizationMutation.isPending ? (
                  <>
                    <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2" />
                    Deleting...
                  </>
                ) : (
                  'Confirm Delete'
                )
              ) : (
                <>
                  <Trash2 className="w-4 h-4 mr-2" />
                  Delete
                </>
              )}
            </Button>
          </div>
        </div>

        {showDeleteConfirm && (
          <Alert variant="destructive">
            <AlertDescription>
              Are you sure you want to delete this organization? This action cannot be undone.
              Click "Confirm Delete" again to proceed.
            </AlertDescription>
          </Alert>
        )}

        {/* Content Tabs */}
        <Tabs defaultValue="overview" className="space-y-6">
          <TabsList>
            <TabsTrigger value="overview">Overview</TabsTrigger>
            <TabsTrigger value="members">
              <Users className="w-4 h-4 mr-2" />
              Members ({organization.members?.length || 0})
            </TabsTrigger>
          </TabsList>

          <TabsContent value="overview" className="space-y-6">
            {/* Stats Cards */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
              <Card>
                <CardContent className="p-4">
                  <div className="text-2xl font-bold text-blue-600">{organization.members?.length || 0}</div>
                  <p className="text-sm text-gray-600">Total Members</p>
                </CardContent>
              </Card>
              
              <Card>
                <CardContent className="p-4">
                  <div className="text-2xl font-bold text-green-600">0</div>
                  <p className="text-sm text-gray-600">Active Ads</p>
                </CardContent>
              </Card>
              
              <Card>
                <CardContent className="p-4">
                  <div className="text-2xl font-bold text-purple-600">0</div>
                  <p className="text-sm text-gray-600">Total Views</p>
                </CardContent>
              </Card>
              
              <Card>
                <CardContent className="p-4">
                  <div className="text-sm font-semibold text-orange-600">
                    {formatDate(organization.createdAt)}
                  </div>
                  <p className="text-sm text-gray-600">Date Created</p>
                </CardContent>
              </Card>
            </div>

            {/* Organization Details */}
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              {/* Contact Information */}
              <Card>
                <CardHeader>
                  <CardTitle>Contact Information</CardTitle>
                </CardHeader>
                <CardContent className="space-y-4">
                  <div>
                    <label className="text-sm font-medium text-gray-700">Phone</label>
                    <p className="text-gray-900">{organization.contactPhone || 'Not provided'}</p>
                  </div>
                  
                  {organization.contactEmail && (
                    <div>
                      <label className="text-sm font-medium text-gray-700">Email</label>
                      <p className="text-gray-900">{organization.contactEmail}</p>
                    </div>
                  )}
                  
                  {organization.website && (
                    <div>
                      <label className="text-sm font-medium text-gray-700">Website</label>
                      <a 
                        href={organization.website} 
                        target="_blank" 
                        rel="noopener noreferrer"
                        className="text-blue-600 hover:underline block"
                      >
                        {organization.website}
                      </a>
                    </div>
                  )}
                </CardContent>
              </Card>

              {/* Location & Address */}
              <Card>
                <CardHeader>
                  <CardTitle>Location & Address</CardTitle>
                </CardHeader>
                <CardContent className="space-y-4">
                  {(organization.city || organization.country) && (
                    <div>
                      <label className="text-sm font-medium text-gray-700">Location</label>
                      <p className="text-gray-900">
                        {[organization.city, organization.country].filter(Boolean).join(', ')}
                      </p>
                    </div>
                  )}
                  
                  {organization.address && (
                    <div>
                      <label className="text-sm font-medium text-gray-700">Address</label>
                      <p className="text-gray-900 whitespace-pre-line">{organization.address}</p>
                    </div>
                  )}
                  
                  <div>
                    <label className="text-sm font-medium text-gray-700">Status</label>
                    <div className="mt-1">
                      <Badge className={`${getStatusBadgeColor(organization.status)}`}>
                        {organization.status}
                      </Badge>
                    </div>
                  </div>
                </CardContent>
              </Card>
            </div>
          </TabsContent>

          <TabsContent value="members">
            <MemberManagement
              organizationId={organizationId}
              canManageMembers={true} // Admin always has management rights
            />
          </TabsContent>
        </Tabs>

        {/* Error Display */}
        {deleteOrganizationMutation.error && (
          <Alert variant="destructive">
            <AlertDescription>
              {deleteOrganizationMutation.error.message || 'Failed to delete organization'}
            </AlertDescription>
          </Alert>
        )}
    </div>
  );
}