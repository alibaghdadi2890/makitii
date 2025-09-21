'use client';

import React, { useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { Card } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Textarea } from '@/components/ui/textarea';
import { Spinner } from '@/components/ui/spinner';
import { FormField } from '@/components/forms/form-field';
import { useAdminAd, useUpdateAdStatus, useDeleteAdminAd } from '@/hooks/use-admin-ads';
import { getImageUrl } from '@/utils/image';

interface AdminAdDetailsPageProps {
  params: Promise<{
    id: string;
  }>;
}

export default function AdminAdDetailsPage({ params }: AdminAdDetailsPageProps) {
  const router = useRouter();
  const [moderationNotes, setModerationNotes] = useState('');
  const [rejectionReason, setRejectionReason] = useState('');
  const [showModerationForm, setShowModerationForm] = useState(false);
  const [selectedAction, setSelectedAction] = useState<'Approved' | 'Rejected' | 'Sold'>('Approved');
  const [resolvedParams, setResolvedParams] = useState<{ id: string } | null>(null);

  // Resolve params Promise in useEffect
  React.useEffect(() => {
    params.then(setResolvedParams);
  }, [params]);

  const { data: ad, isLoading, error } = useAdminAd(resolvedParams?.id || '');
  const updateAdStatus = useUpdateAdStatus();
  const deleteAd = useDeleteAdminAd();

  const handleStatusUpdate = async () => {
    if (!ad) return;
    
    try {
      await updateAdStatus.mutateAsync({
        id: ad.id,
        status: selectedAction,
        moderationNotes: moderationNotes || undefined,
        rejectionReason: selectedAction === 'Rejected' ? (rejectionReason || undefined) : undefined,
      });
      setShowModerationForm(false);
      setModerationNotes('');
      setRejectionReason('');
    } catch (error) {
      console.error('Failed to update ad status:', error);
    }
  };

  const handleDeleteAd = async () => {
    if (!ad) return;
    
    if (confirm(`Are you sure you want to delete the ad "${ad.title}"? This action cannot be undone.`)) {
      try {
        await deleteAd.mutateAsync(ad.id);
        router.push('/admin/ads');
      } catch (error) {
        console.error('Failed to delete ad:', error);
      }
    }
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Draft':
        return 'bg-gray-100 text-gray-800';
      case 'PendingApproval':
        return 'bg-yellow-100 text-yellow-800';
      case 'Approved':
        return 'bg-green-100 text-green-800';
      case 'Rejected':
        return 'bg-red-100 text-red-800';
      case 'Expired':
        return 'bg-orange-100 text-orange-800';
      case 'Sold':
        return 'bg-blue-100 text-blue-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12">
        <Spinner size="lg" />
      </div>
    );
  }

  if (error) {
    return (
      <div className="text-center py-12">
        <p className="text-red-600">Error loading ad: {error.message}</p>
        <Button
          variant="outline"
          onClick={() => router.push('/admin/ads')}
          className="mt-4"
        >
          Back to Ads
        </Button>
      </div>
    );
  }

  if (!ad) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-600">Ad not found</p>
        <Button
          variant="outline"
          onClick={() => router.push('/admin/ads')}
          className="mt-4"
        >
          Back to Ads
        </Button>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">{ad.title}</h1>
          <p className="mt-1 text-gray-600">Ad details and moderation</p>
        </div>
        <div className="flex flex-wrap gap-2">
          <Link href={`/ads/${ad.slug}`} target="_blank">
            <Button variant="outline">View Public</Button>
          </Link>
          
          {ad.status === 'PendingApproval' && (
            <>
              <Button
                onClick={() => {
                  setSelectedAction('Approved');
                  setShowModerationForm(true);
                }}
                className="bg-green-600 hover:bg-green-700 text-white"
              >
                Approve
              </Button>
              <Button
                onClick={() => {
                  setSelectedAction('Rejected');
                  setShowModerationForm(true);
                }}
                variant="outline"
                className="border-red-600 text-red-600 hover:bg-red-50"
              >
                Reject
              </Button>
            </>
          )}
          
          <Button
            variant="outline"
            onClick={() => router.push('/admin/ads')}
          >
            Back to Ads
          </Button>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Ad Information */}
        <div className="lg:col-span-2 space-y-6">
          {/* Basic Info */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Ad Information</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <dt className="text-sm font-medium text-gray-500">Title</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.title}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Slug</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.slug}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Category</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.categoryName}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Price</dt>
                <dd className="mt-1 text-sm text-gray-900">
                  {ad.price ? `$${ad.price.toLocaleString()}` : 'Not specified'}
                </dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Location</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.location || 'Not specified'}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Contact Phone</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.contactPhone || 'Not provided'}</dd>
              </div>
              <div className="md:col-span-2">
                <dt className="text-sm font-medium text-gray-500">Description</dt>
                <dd className="mt-1 text-sm text-gray-900 whitespace-pre-wrap">{ad.description}</dd>
              </div>
            </div>
          </Card>

          {/* User Information */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">User Information</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <dt className="text-sm font-medium text-gray-500">Name</dt>
                <dd className="mt-1 text-sm text-gray-900">
                  {ad.user.firstName} {ad.user.lastName}
                </dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Email</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.user.email}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">City</dt>
                <dd className="mt-1 text-sm text-gray-900">{ad.user.city || 'Not specified'}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">User ID</dt>
                <dd className="mt-1 text-xs text-gray-900 font-mono">{ad.user.id}</dd>
              </div>
            </div>
          </Card>

          {/* Images */}
          {ad.images && ad.images.length > 0 && (
            <Card className="p-6">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Images</h3>
              <div className="grid grid-cols-2 md:grid-cols-3 gap-4">
                {ad.images.map((image, index) => (
                  <div key={index} className="aspect-square">
                    <img
                      src={getImageUrl(image.imageUrl) || ''}
                      alt={`${ad.title} - Image ${index + 1}`}
                      className="w-full h-full object-cover rounded-lg"
                    />
                  </div>
                ))}
              </div>
            </Card>
          )}

          {/* Properties */}
          {ad.properties && ad.properties.length > 0 && (
            <Card className="p-6">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Category Properties</h3>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                {ad.properties.map((property) => (
                  <div key={property.categoryPropertyId}>
                    <dt className="text-sm font-medium text-gray-500">
                      {property.displayName || property.propertyName}
                    </dt>
                    <dd className="mt-1 text-sm text-gray-900">{property.value}</dd>
                  </div>
                ))}
              </div>
            </Card>
          )}
        </div>

        {/* Sidebar */}
        <div className="space-y-6">
          {/* Status */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Status</h3>
            <div className="space-y-4">
              <div>
                <span className={`inline-flex items-center px-3 py-1 rounded-full text-sm font-medium ${getStatusColor(ad.status)}`}>
                  {ad.status}
                </span>
              </div>
              
              {ad.status === 'PendingApproval' && (
                <div className="space-y-2">
                  <Button
                    onClick={() => {
                      setSelectedAction('Approved');
                      setShowModerationForm(true);
                    }}
                    className="w-full bg-green-600 hover:bg-green-700"
                  >
                    Approve
                  </Button>
                  <Button
                    onClick={() => {
                      setSelectedAction('Rejected');
                      setShowModerationForm(true);
                    }}
                    variant="outline"
                    className="w-full border-red-600 text-red-600 hover:bg-red-50"
                  >
                    Reject
                  </Button>
                </div>
              )}
              
              <Button
                onClick={() => {
                  setSelectedAction('Sold');
                  setShowModerationForm(true);
                }}
                variant="outline"
                className="w-full"
              >
                Mark as Sold
              </Button>
            </div>
          </Card>

          {/* Moderation Form */}
          {showModerationForm && (
            <Card className="p-6">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">
                {selectedAction === 'Approved' ? 'Approve Ad' : 
                 selectedAction === 'Rejected' ? 'Reject Ad' : 'Mark as Sold'}
              </h3>
              <div className="space-y-4">
                {selectedAction === 'Rejected' && (
                  <FormField
                    label="Rejection Reason"
                    description="Please provide a reason for rejecting this ad"
                  >
                    <Textarea
                      value={rejectionReason}
                      onChange={(e) => setRejectionReason(e.target.value)}
                      placeholder="Enter rejection reason..."
                      rows={2}
                    />
                  </FormField>
                )}
                
                <FormField
                  label="Moderation Notes"
                  description="Optional internal notes about your decision"
                >
                  <Textarea
                    value={moderationNotes}
                    onChange={(e) => setModerationNotes(e.target.value)}
                    placeholder="Enter internal notes..."
                    rows={3}
                  />
                </FormField>
              </div>
              <div className="flex space-x-2 mt-4">
                <Button
                  onClick={handleStatusUpdate}
                  disabled={updateAdStatus.isPending}
                >
                  {updateAdStatus.isPending ? 'Updating...' : 'Confirm'}
                </Button>
                <Button
                  variant="outline"
                  onClick={() => {
                    setShowModerationForm(false);
                    setModerationNotes('');
                    setRejectionReason('');
                  }}
                >
                  Cancel
                </Button>
              </div>
            </Card>
          )}

          {/* Actions */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Actions</h3>
            <div className="space-y-3">
              <Link href={`/admin/users/${ad.user.id}`}>
                <Button variant="outline" className="w-full justify-start">
                  <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                  </svg>
                  View User Profile
                </Button>
              </Link>
              
              <Button
                variant="outline"
                className="w-full justify-start text-red-600 hover:text-red-700 hover:bg-red-50"
                onClick={handleDeleteAd}
                disabled={deleteAd.isPending}
              >
                <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
                {deleteAd.isPending ? 'Deleting...' : 'Delete Ad'}
              </Button>
            </div>
          </Card>

          {/* Moderation History */}
          {(ad.moderatedAt || ad.moderationNotes) && (
            <Card className="p-6">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Moderation History</h3>
              <div className="space-y-2">
                {ad.moderatedAt && (
                  <div>
                    <dt className="text-xs font-medium text-gray-500 uppercase">Last Moderated</dt>
                    <dd className="text-sm text-gray-900">
                      {new Date(ad.moderatedAt).toLocaleDateString('en-US', {
                        year: 'numeric',
                        month: 'long',
                        day: 'numeric',
                        hour: '2-digit',
                        minute: '2-digit',
                      })}
                    </dd>
                  </div>
                )}
                
                {ad.moderatedBy && (
                  <div>
                    <dt className="text-xs font-medium text-gray-500 uppercase">Moderated By</dt>
                    <dd className="text-sm text-gray-900">{ad.moderatedBy}</dd>
                  </div>
                )}
                
                {ad.moderationNotes && (
                  <div>
                    <dt className="text-xs font-medium text-gray-500 uppercase">Notes</dt>
                    <dd className="text-sm text-gray-900">{ad.moderationNotes}</dd>
                  </div>
                )}
              </div>
            </Card>
          )}

          {/* Metadata */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Metadata</h3>
            <div className="space-y-2">
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">Created</dt>
                <dd className="text-sm text-gray-900">
                  {new Date(ad.createdAt).toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit',
                  })}
                </dd>
              </div>
              
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">Modified</dt>
                <dd className="text-sm text-gray-900">
                  {new Date(ad.updatedAt).toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit',
                  })}
                </dd>
              </div>
              
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">ID</dt>
                <dd className="text-xs text-gray-900 font-mono break-all">{ad.id}</dd>
              </div>
            </div>
          </Card>
        </div>
      </div>
    </div>
  );
}