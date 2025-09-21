'use client';

import { useState } from 'react';
import { Building2, Users, Plus, Settings } from 'lucide-react';
import { DashboardLayout } from '@/components/layout/dashboard-layout';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { OrganizationForm } from '@/components/organizations/organization-form';
import { MemberManagement } from '@/components/organizations/member-management';
import { useMyOrganizations, useUpdateOrganization } from '@/hooks/use-organizations';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { getImageUrl } from '@/utils/image';
import type { UpdateOrganizationRequest } from '@/types';

export default function OrganizationDashboardPage() {
  const [editingOrganization, setEditingOrganization] = useState<string | null>(null);
  const { data: organizations, isLoading } = useMyOrganizations();
  const updateOrganizationMutation = useUpdateOrganization();

  const handleUpdateOrganization = async (organizationId: string, data: UpdateOrganizationRequest) => {
    try {
      await updateOrganizationMutation.mutateAsync({ organizationId, organizationData: data });
      setEditingOrganization(null);
    } catch (error) {
      console.error('Error updating organization:', error);
    }
  };

  if (isLoading) {
    return (
      <DashboardLayout>
        <div className="flex justify-center items-center py-12">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
        </div>
      </DashboardLayout>
    );
  }

  if (!organizations || organizations.length === 0) {
    return (
      <DashboardLayout>
        <div className="max-w-2xl mx-auto text-center py-12">
          <Building2 className="w-16 h-16 text-gray-400 mx-auto mb-4" />
          <h2 className="text-2xl font-bold text-gray-900 mb-2">No Organizations</h2>
          <p className="text-gray-600 mb-6">
            You are not a member of any organizations yet. Submit a request to create or join an organization.
          </p>
          <Button asChild>
            <a href="/dashboard/become-organization">
              <Plus className="w-4 h-4 mr-2" />
              Request Organization
            </a>
          </Button>
        </div>
      </DashboardLayout>
    );
  }

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold text-gray-900">Organization Management</h1>
        </div>

        {/* Organizations List */}
        <div className="space-y-6">
          {organizations.map((org) => (
            <Card key={org.id}>
              <CardHeader>
                <div className="flex items-center justify-between">
                  <div className="flex items-center space-x-3">
                    <div className="w-12 h-12">
                      {org.logoUrl ? (
                        <img
                          src={getImageUrl(org.logoUrl) || org.logoUrl}
                          alt={`${org.name} logo`}
                          className="w-full h-full object-contain rounded border"
                        />
                      ) : (
                        <div className="w-full h-full bg-gray-100 rounded border flex items-center justify-center">
                          <Building2 className="w-6 h-6 text-gray-400" />
                        </div>
                      )}
                    </div>
                    <div>
                      <CardTitle className="flex items-center space-x-2">
                        <span>{org.name}</span>
                        <span className={`px-2 py-1 text-xs rounded-full font-medium ${
                          org.status === 'Active' ? 'bg-green-100 text-green-800' :
                          org.status === 'PendingApproval' ? 'bg-yellow-100 text-yellow-800' :
                          'bg-gray-100 text-gray-800'
                        }`}>
                          {org.status}
                        </span>
                      </CardTitle>
                      <p className="text-sm text-gray-600">{org.description}</p>
                    </div>
                  </div>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setEditingOrganization(
                      editingOrganization === org.id ? null : org.id
                    )}
                  >
                    <Settings className="w-4 h-4 mr-2" />
                    {editingOrganization === org.id ? 'Cancel' : 'Settings'}
                  </Button>
                </div>
              </CardHeader>

              {editingOrganization === org.id ? (
                <CardContent>
                  <OrganizationForm
                    organization={org}
                    onSubmit={(data) => handleUpdateOrganization(org.id, data)}
                    onCancel={() => setEditingOrganization(null)}
                    isLoading={updateOrganizationMutation.isPending}
                  />
                </CardContent>
              ) : (
                <CardContent>
                  <Tabs defaultValue="overview" className="space-y-4">
                    <TabsList>
                      <TabsTrigger value="overview">Overview</TabsTrigger>
                      <TabsTrigger value="members">
                        <Users className="w-4 h-4 mr-2" />
                        Members
                      </TabsTrigger>
                    </TabsList>

                    <TabsContent value="overview" className="space-y-4">
                      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                        <div className="bg-blue-50 p-4 rounded-lg">
                          <div className="flex items-center space-x-2">
                            <Building2 className="w-5 h-5 text-blue-600" />
                            <span className="font-medium text-blue-900">Active Ads</span>
                          </div>
                          <p className="text-2xl font-bold text-blue-600 mt-2">0</p>
                        </div>
                        
                        <div className="bg-green-50 p-4 rounded-lg">
                          <div className="flex items-center space-x-2">
                            <Users className="w-5 h-5 text-green-600" />
                            <span className="font-medium text-green-900">Members</span>
                          </div>
                          <p className="text-2xl font-bold text-green-600 mt-2">
                            {org.memberCount || 0}
                          </p>
                        </div>

                        <div className="bg-purple-50 p-4 rounded-lg">
                          <div className="flex items-center space-x-2">
                            <span className="font-medium text-purple-900">Total Views</span>
                          </div>
                          <p className="text-2xl font-bold text-purple-600 mt-2">0</p>
                        </div>

                        <div className="bg-orange-50 p-4 rounded-lg">
                          <div className="flex items-center space-x-2">
                            <span className="font-medium text-orange-900">Created</span>
                          </div>
                          <p className="text-sm font-semibold text-orange-600 mt-2">
                            {new Date(org.createdAt).toLocaleDateString()}
                          </p>
                        </div>
                      </div>

                      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                        <div>
                          <h3 className="font-semibold text-gray-900 mb-2">Contact Information</h3>
                          <div className="space-y-2 text-sm">
                            <div>
                              <span className="font-medium">Phone:</span> {org.contactPhone}
                            </div>
                            {org.contactEmail && (
                              <div>
                                <span className="font-medium">Email:</span> {org.contactEmail}
                              </div>
                            )}
                            {org.website && (
                              <div>
                                <span className="font-medium">Website:</span> 
                                <a 
                                  href={org.website} 
                                  target="_blank" 
                                  rel="noopener noreferrer"
                                  className="text-blue-600 hover:underline ml-1"
                                >
                                  {org.website.replace(/https?:\/\//, '')}
                                </a>
                              </div>
                            )}
                          </div>
                        </div>

                        <div>
                          <h3 className="font-semibold text-gray-900 mb-2">Location</h3>
                          <div className="space-y-2 text-sm">
                            {(org.city || org.country) && (
                              <div>
                                <span className="font-medium">Location:</span> 
                                {[org.city, org.country].filter(Boolean).join(', ')}
                              </div>
                            )}
                            {org.address && (
                              <div>
                                <span className="font-medium">Address:</span>
                                <p className="text-gray-700 mt-1">{org.address}</p>
                              </div>
                            )}
                          </div>
                        </div>
                      </div>
                    </TabsContent>

                    <TabsContent value="members">
                      <MemberManagement
                        organizationId={org.id}
                        canManageMembers={org.userRole === 'Owner' || org.userRole === 'Admin'}
                      />
                    </TabsContent>
                  </Tabs>
                </CardContent>
              )}
            </Card>
          ))}
        </div>

        {/* Error Display */}
        {updateOrganizationMutation.error && (
          <Alert variant="destructive">
            <AlertDescription>
              {updateOrganizationMutation.error.error || 'Failed to update organization'}
            </AlertDescription>
          </Alert>
        )}
      </div>
    </DashboardLayout>
  );
}