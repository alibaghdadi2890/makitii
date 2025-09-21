'use client';

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Building2 } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Textarea } from '@/components/ui/textarea';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { LogoUpload } from '@/components/forms/logo-upload';
import type { Organization, CreateOrganizationRequest, UpdateOrganizationRequest, ImageUploadResponse } from '@/types';

interface OrganizationFormProps {
  organization?: Organization;
  onSubmit: (data: CreateOrganizationRequest | UpdateOrganizationRequest) => Promise<void>;
  onCancel?: () => void;
  isLoading?: boolean;
  isAdmin?: boolean;
}

export function OrganizationForm({ 
  organization, 
  onSubmit, 
  onCancel, 
  isLoading = false,
  isAdmin = false 
}: OrganizationFormProps) {
  const [uploadedLogo, setUploadedLogo] = useState<ImageUploadResponse | null>(null);

  const {
    register,
    handleSubmit,
    formState: { errors, isValid },
    setValue,
    watch,
  } = useForm<CreateOrganizationRequest>({
    mode: 'onChange',
    defaultValues: {
      name: organization?.name || '',
      description: organization?.description || '',
      contactPhone: organization?.contactPhone || '',
      contactEmail: organization?.contactEmail || '',
      website: organization?.website || '',
      address: organization?.address || '',
      city: organization?.city || '',
      country: organization?.country || '',
      status: organization?.status || 'Draft',
    },
  });

  const handleLogoChange = (logo: ImageUploadResponse | null) => {
    setUploadedLogo(logo);
    // No need to set logoUrl directly, we'll handle tempId in handleFormSubmit
  };

  const handleFormSubmit = async (data: CreateOrganizationRequest | UpdateOrganizationRequest) => {
    // If there's an uploaded logo, send the temp ID for backend processing
    if (uploadedLogo) {
      (data as UpdateOrganizationRequest).logoTempId = uploadedLogo.tempId;
    }
    
    await onSubmit(data);
  };

  return (
    <Card className="max-w-4xl mx-auto">
      <CardHeader>
        <CardTitle className="flex items-center space-x-2">
          <Building2 className="w-6 h-6" />
          <span>{organization ? 'Edit Organization' : 'Create Organization'}</span>
        </CardTitle>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit(handleFormSubmit)} className="space-y-6">
          {/* Logo Upload */}
          <div className="space-y-2">
            <Label>Organization Logo</Label>
            <LogoUpload
              currentLogoUrl={organization?.logoUrl}
              uploadedLogo={uploadedLogo}
              onLogoChange={handleLogoChange}
              size="md"
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Left Column */}
            <div className="space-y-4">
              {/* Organization Name */}
              <div>
                <Label htmlFor="name">Organization Name *</Label>
                <Input
                  id="name"
                  {...register('name', {
                    required: 'Organization name is required',
                    minLength: { value: 2, message: 'Name must be at least 2 characters' },
                  })}
                  className={errors.name ? 'border-red-300' : ''}
                />
                {errors.name && (
                  <p className="text-sm text-red-600 mt-1">{errors.name.message}</p>
                )}
              </div>

              {/* Contact Phone */}
              <div>
                <Label htmlFor="contactPhone">Contact Phone *</Label>
                <Input
                  id="contactPhone"
                  type="tel"
                  {...register('contactPhone', {
                    required: 'Contact phone is required',
                  })}
                  className={errors.contactPhone ? 'border-red-300' : ''}
                />
                {errors.contactPhone && (
                  <p className="text-sm text-red-600 mt-1">{errors.contactPhone.message}</p>
                )}
              </div>

              {/* Contact Email */}
              <div>
                <Label htmlFor="contactEmail">Contact Email</Label>
                <Input
                  id="contactEmail"
                  type="email"
                  {...register('contactEmail', {
                    pattern: {
                      value: /^\S+@\S+$/,
                      message: 'Please enter a valid email',
                    },
                  })}
                  className={errors.contactEmail ? 'border-red-300' : ''}
                />
                {errors.contactEmail && (
                  <p className="text-sm text-red-600 mt-1">{errors.contactEmail.message}</p>
                )}
              </div>

              {/* Website */}
              <div>
                <Label htmlFor="website">Website</Label>
                <Input
                  id="website"
                  type="url"
                  placeholder="https://example.com"
                  {...register('website', {
                    pattern: {
                      value: /^https?:\/\/.+/,
                      message: 'Please enter a valid URL starting with http:// or https://',
                    },
                  })}
                  className={errors.website ? 'border-red-300' : ''}
                />
                {errors.website && (
                  <p className="text-sm text-red-600 mt-1">{errors.website.message}</p>
                )}
              </div>
            </div>

            {/* Right Column */}
            <div className="space-y-4">
              {/* City */}
              <div>
                <Label htmlFor="city">City</Label>
                <Input
                  id="city"
                  {...register('city')}
                />
              </div>

              {/* Country */}
              <div>
                <Label htmlFor="country">Country</Label>
                <Input
                  id="country"
                  {...register('country')}
                />
              </div>

              {/* Status (Admin Only) */}
              {isAdmin && (
                <div>
                  <Label htmlFor="status">Status</Label>
                  <Select
                    value={watch('status')}
                    onValueChange={(value) => setValue('status', value as any)}
                  >
                    <SelectTrigger>
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="Draft">Draft</SelectItem>
                      <SelectItem value="PendingApproval">Pending Approval</SelectItem>
                      <SelectItem value="Active">Active</SelectItem>
                      <SelectItem value="Suspended">Suspended</SelectItem>
                      <SelectItem value="Inactive">Inactive</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              )}
            </div>
          </div>

          {/* Description */}
          <div>
            <Label htmlFor="description">Description *</Label>
            <Textarea
              id="description"
              rows={4}
              placeholder="Describe your organization and its activities"
              {...register('description', {
                required: 'Description is required',
                minLength: { value: 10, message: 'Description must be at least 10 characters' },
              })}
              className={errors.description ? 'border-red-300' : ''}
            />
            {errors.description && (
              <p className="text-sm text-red-600 mt-1">{errors.description.message}</p>
            )}
          </div>

          {/* Address */}
          <div>
            <Label htmlFor="address">Address</Label>
            <Textarea
              id="address"
              rows={3}
              placeholder="Organization address"
              {...register('address')}
            />
          </div>

          {/* Form Actions */}
          <div className="flex items-center justify-end space-x-4 pt-4">
            {onCancel && (
              <Button
                type="button"
                variant="outline"
                onClick={onCancel}
                disabled={isLoading}
              >
                Cancel
              </Button>
            )}
            <Button
              type="submit"
              disabled={!isValid || isLoading}
            >
              {isLoading ? (
                <>
                  <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2" />
                  {organization ? 'Updating...' : 'Creating...'}
                </>
              ) : (
                <>
                  {organization ? 'Update Organization' : 'Create Organization'}
                </>
              )}
            </Button>
          </div>
        </form>
      </CardContent>
    </Card>
  );
}