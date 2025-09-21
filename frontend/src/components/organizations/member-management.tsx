'use client';

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { UserPlus, Search, X } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from '@/components/ui/dialog';
import { OrganizationMemberList } from './organization-member-list';
import { useOrganizationMembers, useAddMember, useUpdateMemberRole, useRemoveMember } from '@/hooks/use-organizations';
import type { AddMemberRequest, OrganizationMemberRole } from '@/types';

interface MemberManagementProps {
  organizationId: string;
  canManageMembers?: boolean;
}

interface AddMemberFormData {
  userEmail: string;
  role: OrganizationMemberRole;
}

export function MemberManagement({ 
  organizationId, 
  canManageMembers = false 
}: MemberManagementProps) {
  const [showAddMemberDialog, setShowAddMemberDialog] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const { data: members, isLoading: membersLoading } = useOrganizationMembers(organizationId);
  const addMemberMutation = useAddMember();
  const updateRoleMutation = useUpdateMemberRole();
  const removeMemberMutation = useRemoveMember();

  const {
    register,
    handleSubmit,
    formState: { errors, isValid },
    reset,
    setValue,
    watch,
  } = useForm<AddMemberFormData>({
    mode: 'onChange',
    defaultValues: {
      role: 'Member',
    },
  });

  const handleAddMember = async (data: AddMemberFormData) => {
    if (isSubmitting) return;

    setIsSubmitting(true);
    try {
      const addMemberData: AddMemberRequest = {
        userEmail: data.userEmail,
        role: data.role,
      };

      await addMemberMutation.mutateAsync({
        organizationId,
        memberData: addMemberData,
      });

      reset();
      setShowAddMemberDialog(false);
    } catch (error) {
      console.error('Error adding member:', error);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleUpdateRole = async (memberId: string, newRole: OrganizationMemberRole) => {
    try {
      await updateRoleMutation.mutateAsync({
        organizationId,
        memberId,
        role: newRole,
      });
    } catch (error) {
      console.error('Error updating member role:', error);
    }
  };

  const handleRemoveMember = async (memberId: string) => {
    if (!confirm('Are you sure you want to remove this member from the organization?')) {
      return;
    }

    try {
      await removeMemberMutation.mutateAsync({
        organizationId,
        memberId,
      });
    } catch (error) {
      console.error('Error removing member:', error);
    }
  };

  return (
    <div className="space-y-6">
      {/* Members List */}
      <OrganizationMemberList
        members={members || []}
        organizationId={organizationId}
        canManageMembers={canManageMembers}
        isLoading={membersLoading}
        onAddMember={canManageMembers ? () => setShowAddMemberDialog(true) : undefined}
        onRemoveMember={canManageMembers ? handleRemoveMember : undefined}
        onUpdateRole={canManageMembers ? handleUpdateRole : undefined}
      />

      {/* Add Member Dialog */}
      <Dialog open={showAddMemberDialog} onOpenChange={setShowAddMemberDialog}>
        <DialogContent className="max-w-md">
          <DialogHeader>
            <DialogTitle className="flex items-center space-x-2">
              <UserPlus className="w-5 h-5" />
              <span>Add Member</span>
            </DialogTitle>
          </DialogHeader>

          <form onSubmit={handleSubmit(handleAddMember)} className="space-y-4">
            {/* User Email */}
            <div>
              <Label htmlFor="userEmail">User Email *</Label>
              <div className="relative">
                <Input
                  id="userEmail"
                  type="email"
                  placeholder="user@example.com"
                  {...register('userEmail', {
                    required: 'Email is required',
                    pattern: {
                      value: /^\S+@\S+$/,
                      message: 'Please enter a valid email address',
                    },
                  })}
                  className={errors.userEmail ? 'border-red-300 pr-10' : 'pr-10'}
                />
                <Search className="absolute right-3 top-1/2 transform -translate-y-1/2 w-4 h-4 text-gray-400" />
              </div>
              {errors.userEmail && (
                <p className="text-sm text-red-600 mt-1">{errors.userEmail.message}</p>
              )}
              <p className="text-xs text-gray-500 mt-1">
                Enter the email address of a registered user
              </p>
            </div>

            {/* Role Selection */}
            <div>
              <Label htmlFor="role">Role *</Label>
              <Select
                value={watch('role')}
                onValueChange={(value) => setValue('role', value as OrganizationMemberRole)}
              >
                <SelectTrigger>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="Member">
                    <div>
                      <div className="font-medium">Member</div>
                      <div className="text-xs text-gray-500">Basic member access</div>
                    </div>
                  </SelectItem>
                  <SelectItem value="Admin">
                    <div>
                      <div className="font-medium">Admin</div>
                      <div className="text-xs text-gray-500">Can manage members and organization</div>
                    </div>
                  </SelectItem>
                  <SelectItem value="Owner">
                    <div>
                      <div className="font-medium">Owner</div>
                      <div className="text-xs text-gray-500">Full control over organization</div>
                    </div>
                  </SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Error Display */}
            {addMemberMutation.error && (
              <div className="p-3 bg-red-50 border border-red-200 rounded-lg">
                <p className="text-sm text-red-600">
                  {addMemberMutation.error.error || 'Failed to add member'}
                </p>
              </div>
            )}

            {/* Form Actions */}
            <div className="flex items-center justify-end space-x-3 pt-2">
              <Button
                type="button"
                variant="outline"
                onClick={() => {
                  setShowAddMemberDialog(false);
                  reset();
                }}
                disabled={isSubmitting}
              >
                Cancel
              </Button>
              <Button
                type="submit"
                disabled={!isValid || isSubmitting}
              >
                {isSubmitting ? (
                  <>
                    <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2" />
                    Adding...
                  </>
                ) : (
                  <>
                    <UserPlus className="w-4 h-4 mr-2" />
                    Add Member
                  </>
                )}
              </Button>
            </div>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  );
}