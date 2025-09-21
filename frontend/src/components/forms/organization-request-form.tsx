'use client';

import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Building2, Send } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Textarea } from '@/components/ui/textarea';
import { useSubmitOrganizationRequest } from '@/hooks/use-organizations';
import type { CreateOrganizationRequestRequest } from '@/types';

interface OrganizationRequestFormProps {
  onSuccess?: () => void;
}

export function OrganizationRequestForm({ onSuccess }: OrganizationRequestFormProps) {
  const [isSubmitting, setIsSubmitting] = useState(false);
  const submitRequest = useSubmitOrganizationRequest();

  const {
    register,
    handleSubmit,
    formState: { errors, isValid },
    reset,
  } = useForm<CreateOrganizationRequestRequest>({
    mode: 'onChange',
  });

  const onSubmit = async (data: CreateOrganizationRequestRequest) => {
    if (isSubmitting) return;

    setIsSubmitting(true);
    try {
      const result = await submitRequest.mutateAsync(data);
      if (result.success) {
        reset();
        onSuccess?.();
      }
    } catch (error) {
      console.error('Error submitting organization request:', error);
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="max-w-2xl mx-auto">
      <div className="text-center mb-6">
        <div className="inline-flex items-center justify-center w-16 h-16 bg-blue-100 rounded-full mb-4">
          <Building2 className="w-8 h-8 text-blue-600" />
        </div>
        <h2 className="text-2xl font-bold text-gray-900 mb-2">
          Request Organization Account
        </h2>
        <p className="text-gray-600">
          Submit a request to create an organization account and start posting ads on behalf of your organization.
        </p>
      </div>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
        {/* Organization Name */}
        <div>
          <Label htmlFor="organizationName" className="text-sm font-medium text-gray-700">
            Organization Name *
          </Label>
          <Input
            id="organizationName"
            type="text"
            placeholder="Enter your organization name"
            {...register('organizationName', {
              required: 'Organization name is required',
              minLength: {
                value: 2,
                message: 'Organization name must be at least 2 characters',
              },
              maxLength: {
                value: 255,
                message: 'Organization name must be less than 255 characters',
              },
            })}
            className={errors.organizationName ? 'border-red-300' : ''}
          />
          {errors.organizationName && (
            <p className="mt-1 text-sm text-red-600">
              {errors.organizationName.message}
            </p>
          )}
        </div>

        {/* Description */}
        <div>
          <Label htmlFor="description" className="text-sm font-medium text-gray-700">
            Organization Description *
          </Label>
          <Textarea
            id="description"
            rows={4}
            placeholder="Describe your organization, its activities, and purpose"
            {...register('description', {
              required: 'Organization description is required',
              minLength: {
                value: 10,
                message: 'Description must be at least 10 characters',
              },
              maxLength: {
                value: 2000,
                message: 'Description must be less than 2000 characters',
              },
            })}
            className={errors.description ? 'border-red-300' : ''}
          />
          {errors.description && (
            <p className="mt-1 text-sm text-red-600">
              {errors.description.message}
            </p>
          )}
        </div>

        {/* Contact Phone */}
        <div>
          <Label htmlFor="contactPhone" className="text-sm font-medium text-gray-700">
            Contact Phone Number *
          </Label>
          <Input
            id="contactPhone"
            type="tel"
            placeholder="Enter organization contact phone"
            {...register('contactPhone', {
              required: 'Contact phone is required',
              pattern: {
                value: /^[\d\s\-\+\(\)]+$/,
                message: 'Please enter a valid phone number',
              },
              maxLength: {
                value: 20,
                message: 'Phone number must be less than 20 characters',
              },
            })}
            className={errors.contactPhone ? 'border-red-300' : ''}
          />
          {errors.contactPhone && (
            <p className="mt-1 text-sm text-red-600">
              {errors.contactPhone.message}
            </p>
          )}
        </div>

        {/* Additional Comments */}
        <div>
          <Label htmlFor="comments" className="text-sm font-medium text-gray-700">
            Additional Comments
            <span className="text-gray-500 font-normal ml-1">(Optional)</span>
          </Label>
          <Textarea
            id="comments"
            rows={3}
            placeholder="Any additional information you'd like to provide about your organization request"
            {...register('comments', {
              maxLength: {
                value: 1000,
                message: 'Comments must be less than 1000 characters',
              },
            })}
            className={errors.comments ? 'border-red-300' : ''}
          />
          {errors.comments && (
            <p className="mt-1 text-sm text-red-600">
              {errors.comments.message}
            </p>
          )}
        </div>

        {/* Error Display */}
        {submitRequest.error && (
          <div className="p-4 bg-red-50 border border-red-200 rounded-lg">
            <p className="text-sm text-red-600">
              {submitRequest.error.error || 'An error occurred while submitting your request'}
            </p>
          </div>
        )}

        {/* Submit Button */}
        <div className="pt-4">
          <Button
            type="submit"
            disabled={!isValid || isSubmitting}
            className="w-full"
          >
            {isSubmitting ? (
              <>
                <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white mr-2" />
                Submitting Request...
              </>
            ) : (
              <>
                <Send className="w-4 h-4 mr-2" />
                Submit Organization Request
              </>
            )}
          </Button>
        </div>
      </form>

      <div className="mt-6 text-center">
        <p className="text-sm text-gray-500">
          Your request will be reviewed by our admin team. You'll be notified via email once your request has been processed.
        </p>
      </div>
    </div>
  );
}