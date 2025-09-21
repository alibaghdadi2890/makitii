'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { OrganizationRequestForm } from '@/components/forms/organization-request-form';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Alert, AlertDescription } from '@/components/ui/alert';
import { CheckCircle, Clock, XCircle } from 'lucide-react';
import { useMyOrganizationRequest, useOrganizationStatus } from '@/hooks/use-organizations';

export default function BecomeOrganizationPage() {
  const router = useRouter();
  const { data: request, isLoading } = useMyOrganizationRequest();
  const { hasOrganizations, hasPendingRequest, canSubmitRequest } = useOrganizationStatus();

  const handleRequestSuccess = () => {
    router.push('/dashboard');
  };

  if (isLoading) {
    return (
      <div className="flex justify-center items-center py-12">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  // User already has organizations
  if (hasOrganizations) {
    return (
      <div className="max-w-2xl mx-auto">
        <Alert>
          <CheckCircle className="h-4 w-4" />
          <AlertDescription>
            You are already a member of an organization. You can manage your organization from your dashboard.
          </AlertDescription>
        </Alert>
      </div>
    );
  }

  // User has a pending request
  if (hasPendingRequest && request) {
    return (
      <div className="max-w-2xl mx-auto">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center space-x-2">
              <Clock className="w-6 h-6 text-yellow-500" />
              <span>Organization Request Pending</span>
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <Alert>
              <Clock className="h-4 w-4" />
              <AlertDescription>
                Your organization request is currently being reviewed by our admin team.
              </AlertDescription>
            </Alert>
            
            <div className="bg-gray-50 p-4 rounded-lg">
              <h3 className="font-semibold text-gray-900 mb-2">Request Details:</h3>
              <div className="space-y-2 text-sm">
                <div>
                  <span className="font-medium">Organization Name:</span> {request.organizationName}
                </div>
                <div>
                  <span className="font-medium">Status:</span> 
                  <span className={`ml-2 px-2 py-1 rounded text-xs font-medium ${
                    request.status === 'Pending' ? 'bg-yellow-100 text-yellow-800' :
                    request.status === 'Approved' ? 'bg-green-100 text-green-800' :
                    'bg-red-100 text-red-800'
                  }`}>
                    {request.status}
                  </span>
                </div>
                <div>
                  <span className="font-medium">Submitted:</span> {new Date(request.submittedAt).toLocaleDateString()}
                </div>
                {request.comments && (
                  <div>
                    <span className="font-medium">Comments:</span>
                    <p className="mt-1 text-gray-700">{request.comments}</p>
                  </div>
                )}
              </div>
            </div>

            <div className="text-sm text-gray-600">
              <p>
                You'll receive an email notification once your request has been processed. 
                If you need to make changes or have questions, please contact our support team.
              </p>
            </div>
          </CardContent>
        </Card>
      </div>
    );
  }

  // User has a rejected request
  if (request?.status === 'Rejected') {
    return (
      <div className="max-w-2xl mx-auto space-y-6">
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center space-x-2">
              <XCircle className="w-6 h-6 text-red-500" />
              <span>Organization Request Declined</span>
            </CardTitle>
          </CardHeader>
          <CardContent>
            <Alert variant="destructive">
              <XCircle className="h-4 w-4" />
              <AlertDescription>
                Your organization request was not approved. You can submit a new request with updated information.
              </AlertDescription>
            </Alert>

            {request.adminComments && (
              <div className="mt-4 p-4 bg-gray-50 rounded-lg">
                <h4 className="font-medium text-gray-900 mb-2">Admin Comments:</h4>
                <p className="text-sm text-gray-700">{request.adminComments}</p>
              </div>
            )}
          </CardContent>
        </Card>

        {/* Allow submitting a new request */}
        <OrganizationRequestForm onSuccess={handleRequestSuccess} />
      </div>
    );
  }

  // User can submit a new request
  if (canSubmitRequest) {
    return <OrganizationRequestForm onSuccess={handleRequestSuccess} />;
  }

  // Fallback
  return (
    <div className="max-w-2xl mx-auto">
      <Alert>
        <AlertDescription>
          Unable to load organization request status. Please try again later.
        </AlertDescription>
      </Alert>
    </div>
  );
}