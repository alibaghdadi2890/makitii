'use client';

import { useState } from 'react';
import { 
  Users, 
  Crown, 
  Shield, 
  User, 
  MoreVertical,
  UserPlus,
  UserMinus,
  Edit
} from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import type { OrganizationMember, OrganizationMemberRole } from '@/types';

interface OrganizationMemberListProps {
  members: OrganizationMember[];
  organizationId: string;
  canManageMembers?: boolean;
  isLoading?: boolean;
  onAddMember?: () => void;
  onRemoveMember?: (memberId: string) => void;
  onUpdateRole?: (memberId: string, newRole: OrganizationMemberRole) => void;
}

export function OrganizationMemberList({ 
  members, 
  organizationId,
  canManageMembers = false,
  isLoading = false,
  onAddMember,
  onRemoveMember,
  onUpdateRole
}: OrganizationMemberListProps) {
  const [expandedMember, setExpandedMember] = useState<string | null>(null);

  const getRoleIcon = (role: OrganizationMemberRole) => {
    switch (role) {
      case 'Owner':
        return <Crown className="w-4 h-4 text-yellow-500" />;
      case 'Admin':
        return <Shield className="w-4 h-4 text-blue-500" />;
      case 'Member':
        return <User className="w-4 h-4 text-gray-500" />;
      default:
        return <User className="w-4 h-4 text-gray-500" />;
    }
  };

  const getRoleBadgeColor = (role: OrganizationMemberRole) => {
    switch (role) {
      case 'Owner':
        return 'bg-yellow-100 text-yellow-800';
      case 'Admin':
        return 'bg-blue-100 text-blue-800';
      case 'Member':
        return 'bg-gray-100 text-gray-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  if (isLoading) {
    return (
      <Card className="p-6">
        <div className="flex items-center justify-between mb-6">
          <div className="h-6 bg-gray-200 rounded w-32 animate-pulse"></div>
          <div className="h-8 bg-gray-200 rounded w-20 animate-pulse"></div>
        </div>
        <div className="space-y-4">
          {[...Array(3)].map((_, i) => (
            <div key={i} className="animate-pulse flex items-center space-x-4 p-4 border rounded-lg">
              <div className="w-12 h-12 bg-gray-200 rounded-full"></div>
              <div className="flex-grow">
                <div className="h-4 bg-gray-200 rounded mb-2 w-1/2"></div>
                <div className="h-3 bg-gray-200 rounded w-1/3"></div>
              </div>
              <div className="h-6 bg-gray-200 rounded w-16"></div>
            </div>
          ))}
        </div>
      </Card>
    );
  }

  return (
    <Card className="p-6">
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center space-x-2">
          <Users className="w-5 h-5 text-gray-500" />
          <h3 className="text-lg font-semibold text-gray-900">
            Members ({members.length})
          </h3>
        </div>
        {canManageMembers && onAddMember && (
          <Button onClick={onAddMember} size="sm" className="flex items-center space-x-2">
            <UserPlus className="w-4 h-4" />
            <span>Add Member</span>
          </Button>
        )}
      </div>

      {/* Member List */}
      {members.length > 0 ? (
        <div className="space-y-4">
          {members.map((member) => (
            <div 
              key={member.id} 
              className="flex items-center space-x-4 p-4 border rounded-lg hover:bg-gray-50 transition-colors"
            >
              {/* Avatar */}
              <div className="flex-shrink-0">
                <div className="w-12 h-12 bg-gray-100 rounded-full flex items-center justify-center overflow-hidden">
                  {member.user?.profileImageUrl ? (
                    <img
                      src={member.user.profileImageUrl}
                      alt={member.user.fullName}
                      className="w-full h-full object-cover"
                    />
                  ) : (
                    <span className="text-lg font-semibold text-gray-600">
                      {member.user?.fullName?.charAt(0)?.toUpperCase() || '?'}
                    </span>
                  )}
                </div>
              </div>

              {/* Member Info */}
              <div className="flex-grow">
                <div className="flex items-center space-x-3 mb-1">
                  <h4 className="font-semibold text-gray-900">
                    {member.user?.fullName || 'Unknown User'}
                  </h4>
                  {getRoleIcon(member.role)}
                </div>
                
                <div className="flex items-center space-x-4 text-sm text-gray-600">
                  <span>Joined {new Date(member.joinedAt).toLocaleDateString()}</span>
                  {member.user?.city && (
                    <>
                      <span>•</span>
                      <span>{member.user.city}</span>
                    </>
                  )}
                  {!member.isActive && (
                    <>
                      <span>•</span>
                      <span className="text-red-600">Inactive</span>
                    </>
                  )}
                </div>

                {member.user?.email && (
                  <p className="text-sm text-gray-500 mt-1">
                    {member.user.email}
                  </p>
                )}
              </div>

              {/* Role Badge */}
              <div className="flex items-center space-x-3">
                <span className={`px-2 py-1 text-xs rounded-full font-medium ${getRoleBadgeColor(member.role)}`}>
                  {member.role}
                </span>

                {/* Actions Menu */}
                {canManageMembers && member.role !== 'Owner' && (
                  <div className="relative">
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => setExpandedMember(expandedMember === member.id ? null : member.id)}
                      className="p-1 h-8 w-8"
                    >
                      <MoreVertical className="w-4 h-4" />
                    </Button>

                    {expandedMember === member.id && (
                      <div className="absolute right-0 top-full mt-1 w-48 bg-white border border-gray-200 rounded-lg shadow-lg z-10">
                        <div className="p-1">
                          {/* Update Role Options */}
                          {member.role !== 'Admin' && (
                            <button
                              onClick={() => {
                                onUpdateRole?.(member.id, 'Admin');
                                setExpandedMember(null);
                              }}
                              className="flex items-center space-x-2 w-full px-3 py-2 text-sm text-gray-700 hover:bg-gray-100 rounded"
                            >
                              <Shield className="w-4 h-4" />
                              <span>Make Admin</span>
                            </button>
                          )}
                          
                          {member.role !== 'Member' && (
                            <button
                              onClick={() => {
                                onUpdateRole?.(member.id, 'Member');
                                setExpandedMember(null);
                              }}
                              className="flex items-center space-x-2 w-full px-3 py-2 text-sm text-gray-700 hover:bg-gray-100 rounded"
                            >
                              <User className="w-4 h-4" />
                              <span>Make Member</span>
                            </button>
                          )}

                          <hr className="my-1" />

                          {/* Remove Member */}
                          <button
                            onClick={() => {
                              onRemoveMember?.(member.id);
                              setExpandedMember(null);
                            }}
                            className="flex items-center space-x-2 w-full px-3 py-2 text-sm text-red-600 hover:bg-red-50 rounded"
                          >
                            <UserMinus className="w-4 h-4" />
                            <span>Remove Member</span>
                          </button>
                        </div>
                      </div>
                    )}
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="text-center py-8">
          <Users className="w-12 h-12 text-gray-400 mx-auto mb-4" />
          <h4 className="text-lg font-semibold text-gray-900 mb-2">No Members</h4>
          <p className="text-gray-600 mb-4">
            This organization doesn't have any members yet.
          </p>
          {canManageMembers && onAddMember && (
            <Button onClick={onAddMember} variant="outline">
              <UserPlus className="w-4 h-4 mr-2" />
              Add First Member
            </Button>
          )}
        </div>
      )}

      {/* Click outside to close menu */}
      {expandedMember && (
        <div 
          className="fixed inset-0 z-0" 
          onClick={() => setExpandedMember(null)}
        />
      )}
    </Card>
  );
}