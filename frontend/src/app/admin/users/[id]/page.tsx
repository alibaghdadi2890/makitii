'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { Card } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { useAdminUser, useUpdateAdminUser, useDeleteAdminUser } from '@/hooks/use-admin-users';

interface AdminUserDetailsPageProps {
  params: Promise<{
    id: string;
  }>;
}

export default function AdminUserDetailsPage({ params }: AdminUserDetailsPageProps) {
  const router = useRouter();
  const [isEditingRoles, setIsEditingRoles] = useState(false);
  const [editedRoles, setEditedRoles] = useState<string[]>([]);
  const [resolvedParams, setResolvedParams] = useState<{ id: string } | null>(null);
  
  useEffect(() => {
    params.then(setResolvedParams);
  }, [params]);

  const { data: user, isLoading, error } = useAdminUser(resolvedParams?.id || '');
  const updateUser = useUpdateAdminUser();
  const deleteUser = useDeleteAdminUser();

  const availableRoles = ['user', 'moderator', 'admin', 'super-admin'];

  const handleStatusToggle = async () => {
    if (!user) return;
    
    try {
      await updateUser.mutateAsync({
        id: user.id,
        isActive: !user.isActive,
      });
    } catch (error) {
      console.error('Failed to update user status:', error);
    }
  };

  const handleRoleUpdate = async () => {
    if (!user) return;
    
    try {
      await updateUser.mutateAsync({
        id: user.id,
        roles: editedRoles,
      });
      setIsEditingRoles(false);
    } catch (error) {
      console.error('Failed to update user roles:', error);
    }
  };

  const handleDeleteUser = async () => {
    if (!user) return;
    
    if (confirm(`Are you sure you want to delete the user "${user.firstName} ${user.lastName}"? This action cannot be undone and will also delete all their ads.`)) {
      try {
        await deleteUser.mutateAsync(user.id);
        router.push('/admin/users');
      } catch (error) {
        console.error('Failed to delete user:', error);
      }
    }
  };

  const startEditingRoles = () => {
    if (user) {
      setEditedRoles([...user.roles]);
      setIsEditingRoles(true);
    }
  };

  const cancelEditingRoles = () => {
    setIsEditingRoles(false);
    setEditedRoles([]);
  };

  const toggleRole = (role: string) => {
    if (editedRoles.includes(role)) {
      setEditedRoles(editedRoles.filter(r => r !== role));
    } else {
      setEditedRoles([...editedRoles, role]);
    }
  };

  const getRoleBadgeColor = (role: string) => {
    switch (role) {
      case 'super-admin':
        return 'bg-purple-100 text-purple-800';
      case 'admin':
        return 'bg-blue-100 text-blue-800';
      case 'moderator':
        return 'bg-yellow-100 text-yellow-800';
      case 'user':
        return 'bg-gray-100 text-gray-800';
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
        <p className="text-red-600">Error loading user: {error.message}</p>
        <Button
          variant="outline"
          onClick={() => router.push('/admin/users')}
          className="mt-4"
        >
          Back to Users
        </Button>
      </div>
    );
  }

  if (!user) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-600">User not found</p>
        <Button
          variant="outline"
          onClick={() => router.push('/admin/users')}
          className="mt-4"
        >
          Back to Users
        </Button>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex justify-between items-center">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">
            {user.firstName} {user.lastName}
          </h1>
          <p className="mt-1 text-gray-600">User profile and management</p>
        </div>
        <div className="flex space-x-2">
          <Link href={`/admin/ads?userId=${user.id}`}>
            <Button variant="outline">View User's Ads</Button>
          </Link>
          <Button
            variant="outline"
            onClick={() => router.push('/admin/users')}
          >
            Back to Users
          </Button>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* User Information */}
        <div className="lg:col-span-2 space-y-6">
          {/* Basic Info */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">User Information</h3>
            <dl className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <dt className="text-sm font-medium text-gray-500">First Name</dt>
                <dd className="mt-1 text-sm text-gray-900">{user.firstName}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Last Name</dt>
                <dd className="mt-1 text-sm text-gray-900">{user.lastName}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Email</dt>
                <dd className="mt-1 text-sm text-gray-900">{user.email}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">City</dt>
                <dd className="mt-1 text-sm text-gray-900">{user.city || 'Not specified'}</dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Status</dt>
                <dd className="mt-1">
                  <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${
                    user.isActive
                      ? 'bg-green-100 text-green-800'
                      : 'bg-red-100 text-red-800'
                  }`}>
                    {user.isActive ? 'Active' : 'Inactive'}
                  </span>
                </dd>
              </div>
              <div>
                <dt className="text-sm font-medium text-gray-500">Last Login</dt>
                <dd className="mt-1 text-sm text-gray-900">
                  {user.lastLoginAt 
                    ? new Date(user.lastLoginAt).toLocaleDateString('en-US', {
                        year: 'numeric',
                        month: 'long',
                        day: 'numeric',
                        hour: '2-digit',
                        minute: '2-digit',
                      })
                    : 'Never'}
                </dd>
              </div>
            </dl>
          </Card>

          {/* Roles Management */}
          <Card className="p-6">
            <div className="flex justify-between items-center mb-4">
              <h3 className="text-lg font-semibold text-gray-900">Roles & Permissions</h3>
              {!isEditingRoles && (
                <Button variant="outline" size="sm" onClick={startEditingRoles}>
                  Edit Roles
                </Button>
              )}
            </div>
            
            {isEditingRoles ? (
              <div className="space-y-4">
                <div className="space-y-2">
                  {availableRoles.map((role) => (
                    <label key={role} className="flex items-center space-x-2">
                      <input
                        type="checkbox"
                        checked={editedRoles.includes(role)}
                        onChange={() => toggleRole(role)}
                        className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                      />
                      <span className="text-sm text-gray-700 capitalize">{role}</span>
                    </label>
                  ))}
                </div>
                <div className="flex space-x-2">
                  <Button
                    onClick={handleRoleUpdate}
                    disabled={updateUser.isPending}
                  >
                    {updateUser.isPending ? 'Saving...' : 'Save Changes'}
                  </Button>
                  <Button variant="outline" onClick={cancelEditingRoles}>
                    Cancel
                  </Button>
                </div>
              </div>
            ) : (
              <div className="flex flex-wrap gap-2">
                {user.roles.map((role) => (
                  <span
                    key={role}
                    className={`inline-flex items-center px-3 py-1 rounded-full text-sm font-medium ${getRoleBadgeColor(role)}`}
                  >
                    {role}
                  </span>
                ))}
              </div>
            )}
          </Card>

          {/* Ads Statistics */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Ads Statistics</h3>
            <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
              <div className="text-center">
                <div className="text-2xl font-bold text-blue-600">{user.totalAds}</div>
                <div className="text-sm text-gray-500">Total Ads</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-green-600">{user.approvedAds}</div>
                <div className="text-sm text-gray-500">Approved</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-yellow-600">{user.pendingAds}</div>
                <div className="text-sm text-gray-500">Pending</div>
              </div>
              <div className="text-center">
                <div className="text-2xl font-bold text-red-600">{user.rejectedAds}</div>
                <div className="text-sm text-gray-500">Rejected</div>
              </div>
            </div>
          </Card>
        </div>

        {/* Sidebar */}
        <div className="space-y-6">
          {/* Actions */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Actions</h3>
            <div className="space-y-3">
              <Button
                onClick={handleStatusToggle}
                disabled={updateUser.isPending}
                className={`w-full justify-start ${
                  user.isActive 
                    ? 'bg-red-600 hover:bg-red-700' 
                    : 'bg-green-600 hover:bg-green-700'
                }`}
              >
                <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d={
                    user.isActive 
                      ? "M18.364 18.364A9 9 0 005.636 5.636m12.728 12.728L5.636 5.636m12.728 12.728L5.636 5.636"
                      : "M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"
                  } />
                </svg>
                {updateUser.isPending 
                  ? 'Updating...' 
                  : user.isActive ? 'Deactivate User' : 'Activate User'}
              </Button>
              
              <Link href={`/admin/ads?userId=${user.id}`}>
                <Button variant="outline" className="w-full justify-start">
                  <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5H7a2 2 0 00-2 2v10a2 2 0 002 2h8a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
                  </svg>
                  View User's Ads
                </Button>
              </Link>
              
              <Button
                variant="outline"
                className="w-full justify-start text-red-600 hover:text-red-700 hover:bg-red-50"
                onClick={handleDeleteUser}
                disabled={deleteUser.isPending}
              >
                <svg className="mr-2 h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
                {deleteUser.isPending ? 'Deleting...' : 'Delete User'}
              </Button>
            </div>
          </Card>

          {/* Quick Stats */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Quick Stats</h3>
            <div className="space-y-3">
              <div className="flex justify-between">
                <span className="text-sm text-gray-500">Account Status</span>
                <span className={`text-sm font-medium ${user.isActive ? 'text-green-600' : 'text-red-600'}`}>
                  {user.isActive ? 'Active' : 'Inactive'}
                </span>
              </div>
              <div className="flex justify-between">
                <span className="text-sm text-gray-500">Total Roles</span>
                <span className="text-sm font-medium text-gray-900">{user.roles.length}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-sm text-gray-500">Ad Success Rate</span>
                <span className="text-sm font-medium text-gray-900">
                  {user.totalAds > 0 
                    ? `${Math.round((user.approvedAds / user.totalAds) * 100)}%`
                    : 'N/A'}
                </span>
              </div>
            </div>
          </Card>

          {/* Metadata */}
          <Card className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Account Information</h3>
            <div className="space-y-2">
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">Created</dt>
                <dd className="text-sm text-gray-900">
                  {new Date(user.createdAt).toLocaleDateString('en-US', {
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
                  {new Date(user.modifiedAt).toLocaleDateString('en-US', {
                    year: 'numeric',
                    month: 'long',
                    day: 'numeric',
                    hour: '2-digit',
                    minute: '2-digit',
                  })}
                </dd>
              </div>
              
              <div>
                <dt className="text-xs font-medium text-gray-500 uppercase">User ID</dt>
                <dd className="text-xs text-gray-900 font-mono break-all">{user.id}</dd>
              </div>
            </div>
          </Card>
        </div>
      </div>
    </div>
  );
}