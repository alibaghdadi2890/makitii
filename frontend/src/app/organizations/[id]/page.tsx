'use client';

import { useParams } from 'next/navigation';
import { MainLayout } from '@/components/layout/main-layout';
import { OrganizationProfile } from '@/components/organizations/organization-profile';

export default function OrganizationPage() {
  const params = useParams();
  const organizationId = params.id as string;

  return (
    <MainLayout>
      <OrganizationProfile organizationId={organizationId} />
    </MainLayout>
  );
}