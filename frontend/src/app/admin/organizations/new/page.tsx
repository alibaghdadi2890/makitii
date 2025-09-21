'use client';

import { useRouter } from 'next/navigation';
import { OrganizationForm } from '@/components/organizations/organization-form';
import { useAdminCreateOrganization } from '@/hooks/use-admin-organizations';
import type { CreateOrganizationRequest } from '@/types';

export default function NewOrganizationPage() {
  const router = useRouter();
  const createOrganizationMutation = useAdminCreateOrganization();

  const handleSubmit = async (data: CreateOrganizationRequest) => {
    try {
      const result = await createOrganizationMutation.mutateAsync(data);
      if (result.success) {
        router.push(`/admin/organizations/${result.data.id}`);
      }
    } catch (error) {
      console.error('Error creating organization:', error);
    }
  };

  const handleCancel = () => {
    router.push('/admin/organizations');
  };

  return (
    <div className="space-y-6">
      <div className="mb-6">
        <h1 className="text-2xl font-bold text-gray-900">Create New Organization</h1>
        <p className="text-gray-600">Create a new organization directly from the admin panel</p>
      </div>

      <OrganizationForm
        onSubmit={handleSubmit}
        onCancel={handleCancel}
        isLoading={createOrganizationMutation.isPending}
        isAdmin={true}
      />

      {/* Error Display */}
      {createOrganizationMutation.error && (
        <div className="mt-6 max-w-4xl mx-auto">
          <div className="p-4 bg-red-50 border border-red-200 rounded-lg">
            <p className="text-sm text-red-600">
              {createOrganizationMutation.error.error || 'Failed to create organization'}
            </p>
          </div>
        </div>
      )}
    </div>
  );
}