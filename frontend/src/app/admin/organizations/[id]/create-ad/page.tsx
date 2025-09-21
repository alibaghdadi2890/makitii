'use client';

import { useState, useEffect } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { useForm, useFieldArray } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { ArrowLeft, Building2 } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Badge } from '@/components/ui/badge';
import { FormField } from '@/components/forms/form-field';
import { ImageUpload } from '@/components/forms/image-upload';
import { useAdminCategories, useAdminCategory } from '@/hooks/use-admin-categories';
import { useCreateOrganizationAd } from '@/hooks/use-admin-ads';
import { useAdminOrganization } from '@/hooks/use-admin-organizations';
import type { ImageUploadResponse, CreateAdRequest } from '@/types';

// Form schema for organization ads (excludes contact fields)
const organizationAdFormSchema = z.object({
  title: z.string().min(3, 'Title must be at least 3 characters').max(100, 'Title too long'),
  description: z.string().min(10, 'Description must be at least 10 characters').max(5000, 'Description too long'),
  price: z.number().min(0, 'Price must be positive').optional().nullable(),
  currency: z.string().default('USD'),
  isPriceNegotiable: z.boolean().default(false),
  categoryId: z.string().uuid('Please select a category'),
  tags: z.string().optional(),
  properties: z.array(z.object({
    categoryPropertyId: z.string().uuid(),
    value: z.string(),
  })).default([]),
});

type OrganizationAdFormData = z.infer<typeof organizationAdFormSchema>;

export default function CreateOrganizationAdPage() {
  const params = useParams();
  const router = useRouter();
  const organizationId = params.id as string;
  
  const [selectedCategoryId, setSelectedCategoryId] = useState<string>('');
  const [uploadedImages, setUploadedImages] = useState<ImageUploadResponse[]>([]);
  
  const { data: organization, isLoading: organizationLoading } = useAdminOrganization(organizationId);
  const { data: categories, isLoading: categoriesLoading } = useAdminCategories(true);
  const { data: selectedCategory, isLoading: categoryLoading } = useAdminCategory(selectedCategoryId);
  const createOrganizationAdMutation = useCreateOrganizationAd();

  const form = useForm<OrganizationAdFormData>({
    resolver: zodResolver(organizationAdFormSchema),
    defaultValues: {
      title: '',
      description: '',
      price: null,
      currency: 'USD',
      isPriceNegotiable: false,
      categoryId: '',
      tags: '',
      properties: [],
    },
  });

  const { fields, replace } = useFieldArray({
    control: form.control,
    name: 'properties',
  });

  // Watch category changes
  const watchedCategoryId = form.watch('categoryId');

  // Update selected category when form category changes
  useEffect(() => {
    if (watchedCategoryId !== selectedCategoryId) {
      setSelectedCategoryId(watchedCategoryId);
    }
  }, [watchedCategoryId, selectedCategoryId]);

  // Update properties array when category changes
  useEffect(() => {
    if (selectedCategory?.properties) {
      const newProperties = selectedCategory.properties.map(prop => ({
        categoryPropertyId: prop.id,
        value: prop.defaultValue || '',
      }));
      replace(newProperties);
    } else {
      replace([]);
    }
  }, [selectedCategory, replace]);

  const onSubmit = async (data: OrganizationAdFormData) => {
    try {
      // Filter out empty properties
      const filteredProperties = data.properties.filter(prop => prop.value.trim() !== '');

      // Prepare image metadata
      const images = uploadedImages.map((img, index) => ({
        tempId: img.tempId,
        displayOrder: index,
        isPrimary: index === 0,
        altText: `${data.title} - Image ${index + 1}`,
      }));

      const createAdRequest: CreateAdRequest = {
        title: data.title,
        description: data.description,
        price: data.price || undefined,
        currency: data.currency,
        isPriceNegotiable: data.isPriceNegotiable,
        categoryId: data.categoryId,
        tags: data.tags || undefined,
        properties: filteredProperties,
        images,
        // Contact details will be populated from organization on the backend
      };

      await createOrganizationAdMutation.mutateAsync({
        organizationId,
        adData: createAdRequest
      });
      
      // Redirect to organization details page
      router.push(`/admin/organizations/${organizationId}`);
    } catch (error) {
      console.error('Error creating organization ad:', error);
    }
  };

  const isLoading = organizationLoading || categoriesLoading || categoryLoading || form.formState.isSubmitting;

  if (organizationLoading) {
    return (
      <div className="flex justify-center items-center py-12">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
      </div>
    );
  }

  if (!organization) {
    return (
      <div className="text-center py-12">
        <p className="text-gray-500">Organization not found</p>
        <Button 
          variant="outline" 
          onClick={() => router.back()}
          className="mt-4"
        >
          <ArrowLeft className="w-4 h-4 mr-2" />
          Go Back
        </Button>
      </div>
    );
  }

  return (
    <div className="max-w-4xl mx-auto space-y-8">
      {/* Header */}
      <div className="flex items-start justify-between">
        <div>
          <div className="flex items-center space-x-4 mb-2">
            <Button
              variant="ghost"
              size="sm"
              onClick={() => router.back()}
              className="pl-0"
            >
              <ArrowLeft className="w-4 h-4 mr-2" />
              Back
            </Button>
          </div>
          <h1 className="text-2xl font-bold text-gray-900">Create Ad for Organization</h1>
          <div className="flex items-center space-x-3 mt-2">
            <div className="w-8 h-8">
              {organization.logoUrl ? (
                <img
                  src={organization.logoUrl}
                  alt={`${organization.name} logo`}
                  className="w-full h-full object-contain rounded border"
                />
              ) : (
                <div className="w-full h-full bg-gray-100 rounded border flex items-center justify-center">
                  <Building2 className="w-4 h-4 text-gray-400" />
                </div>
              )}
            </div>
            <div>
              <p className="font-semibold text-gray-900">{organization.name}</p>
              <p className="text-sm text-gray-500">Contact details will be used from organization</p>
            </div>
          </div>
        </div>
        <Badge 
          variant={organization.status === 'Active' ? 'default' : 'secondary'}
        >
          {organization.status}
        </Badge>
      </div>

      <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-8">
        {/* Basic Information */}
        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-6">Basic Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="md:col-span-2">
              <FormField
                label="Title"
                required
                error={form.formState.errors.title?.message}
              >
                <Input
                  {...form.register('title')}
                  placeholder="Enter a descriptive title for the ad"
                />
              </FormField>
            </div>

            <div className="md:col-span-2">
              <FormField
                label="Description"
                required
                error={form.formState.errors.description?.message}
              >
                <textarea
                  {...form.register('description')}
                  rows={4}
                  className="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                  placeholder="Provide a detailed description of the item or service"
                />
              </FormField>
            </div>

            <FormField
              label="Category"
              required
              error={form.formState.errors.categoryId?.message}
            >
              <select
                {...form.register('categoryId')}
                className="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
              >
                <option value="">Select a category</option>
                {categories?.filter(cat => cat.isActive).map((category) => (
                  <option key={category.id} value={category.id}>
                    {category.name}
                  </option>
                ))}
              </select>
            </FormField>

            <FormField
              label="Tags"
              error={form.formState.errors.tags?.message}
              description="Separate tags with commas"
            >
              <Input
                {...form.register('tags')}
                placeholder="tag1, tag2, tag3"
              />
            </FormField>
          </div>
        </Card>

        {/* Pricing */}
        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-6">Pricing</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <FormField
              label="Price"
              error={form.formState.errors.price?.message}
            >
              <Input
                type="number"
                step="0.01"
                {...form.register('price', { valueAsNumber: true })}
                placeholder="0.00"
              />
            </FormField>

            <FormField
              label="Currency"
              error={form.formState.errors.currency?.message}
            >
              <select
                {...form.register('currency')}
                className="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
              >
                <option value="USD">USD - US Dollar</option>
                <option value="EUR">EUR - Euro</option>
                <option value="GBP">GBP - British Pound</option>
              </select>
            </FormField>

            <div className="md:col-span-2">
              <FormField
                label="Price Negotiable"
                error={form.formState.errors.isPriceNegotiable?.message}
              >
                <div className="flex items-center space-x-2">
                  <input
                    type="checkbox"
                    {...form.register('isPriceNegotiable')}
                    className="rounded border-gray-300 text-blue-600 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                  />
                  <span className="text-sm text-gray-700">Price is negotiable</span>
                </div>
              </FormField>
            </div>
          </div>
        </Card>

        {/* Contact Information Note */}
        <Card className="p-6 bg-blue-50 border-blue-200">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Contact Information</h2>
          <div className="space-y-2">
            <div className="flex items-center justify-between">
              <span className="text-sm font-medium text-gray-700">Contact Phone:</span>
              <span className="text-sm text-gray-900">{organization.contactPhone}</span>
            </div>
            {organization.contactEmail && (
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium text-gray-700">Contact Email:</span>
                <span className="text-sm text-gray-900">{organization.contactEmail}</span>
              </div>
            )}
            {organization.city && (
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium text-gray-700">City:</span>
                <span className="text-sm text-gray-900">{organization.city}</span>
              </div>
            )}
            {organization.country && (
              <div className="flex items-center justify-between">
                <span className="text-sm font-medium text-gray-700">Country:</span>
                <span className="text-sm text-gray-900">{organization.country}</span>
              </div>
            )}
          </div>
          <p className="text-xs text-blue-600 mt-3">
            These contact details from the organization will be automatically used for the ad.
          </p>
        </Card>

        {/* Dynamic Properties */}
        {selectedCategory && selectedCategory.properties.length > 0 && (
          <Card className="p-6">
            <h2 className="text-lg font-semibold text-gray-900 mb-6">Category Properties</h2>
            {categoryLoading ? (
              <div className="text-center py-4">
                <p className="text-gray-500">Loading category properties...</p>
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                {selectedCategory.properties.map((property, index) => {
                  const fieldName = `properties.${index}.value` as const;
                  const errorPath = form.formState.errors.properties?.[index]?.value;
                  
                  return (
                    <FormField
                      key={property.id}
                      label={property.displayName || property.name}
                      required={property.isRequired}
                      error={errorPath?.message}
                      description={property.description || property.helpText}
                    >
                      {property.propertyTypeName === 'Text' && (
                        <Input
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
                          maxLength={property.maxLength}
                        />
                      )}
                      
                      {property.propertyTypeName === 'Number' && (
                        <Input
                          type="number"
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
                          min={property.minValue}
                          max={property.maxValue}
                        />
                      )}
                      
                      {property.propertyTypeName === 'Email' && (
                        <Input
                          type="email"
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
                        />
                      )}
                      
                      {property.propertyTypeName === 'Phone' && (
                        <Input
                          type="tel"
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
                        />
                      )}
                      
                      {property.propertyTypeName === 'Url' && (
                        <Input
                          type="url"
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
                        />
                      )}
                      
                      {property.propertyTypeName === 'Date' && (
                        <Input
                          type="date"
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                        />
                      )}
                      
                      {(property.propertyTypeName === 'Boolean' || property.propertyTypeName === 'Checkbox') && (
                        <div className="flex items-center space-x-2">
                          <input
                            type="checkbox"
                            {...form.register(fieldName)}
                            className="rounded border-gray-300 text-blue-600 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                          />
                          <span className="text-sm text-gray-700">{property.helpText || 'Yes'}</span>
                        </div>
                      )}
                      
                      {property.propertyTypeName === 'Dropdown' && (
                        <select
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          className="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                        >
                          <option value="">Select {property.displayName.toLowerCase()}</option>
                          {property.options.map((option, optionIndex) => (
                            <option key={optionIndex} value={option}>
                              {option}
                            </option>
                          ))}
                        </select>
                      )}
                      
                      {property.propertyTypeName === 'Radio' && (
                        <div className="space-y-2">
                          {property.options.map((option, optionIndex) => (
                            <div key={optionIndex} className="flex items-center space-x-2">
                              <input
                                type="radio"
                                {...form.register(fieldName, {
                                  required: property.isRequired ? `${property.displayName} is required` : false,
                                })}
                                value={option}
                                className="border-gray-300 text-blue-600 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                              />
                              <span className="text-sm text-gray-700">{option}</span>
                            </div>
                          ))}
                        </div>
                      )}
                    </FormField>
                  );
                })}
              </div>
            )}
          </Card>
        )}

        {/* Images */}
        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-6">Images</h2>
          <ImageUpload
            images={uploadedImages}
            onImagesChange={setUploadedImages}
            maxImages={5}
          />
        </Card>

        {/* Submit Button */}
        <div className="flex justify-end space-x-4">
          <Button
            type="button"
            variant="outline"
            onClick={() => router.back()}
          >
            Cancel
          </Button>
          <Button
            type="submit"
            disabled={isLoading || createOrganizationAdMutation.isPending}
          >
            {isLoading || createOrganizationAdMutation.isPending ? 'Creating...' : 'Create Ad'}
          </Button>
        </div>

        {/* Error Display */}
        {createOrganizationAdMutation.error && (
          <div className="p-4 bg-red-50 border border-red-200 rounded-md">
            <p className="text-red-800">
              {createOrganizationAdMutation.error.message || 'Failed to create ad'}
            </p>
          </div>
        )}
      </form>
    </div>
  );
}