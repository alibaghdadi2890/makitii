'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useForm, useFieldArray } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { FormField } from '@/components/forms/form-field';
import { ImageUpload } from '@/components/forms/image-upload';
import { useCategories, useCategory } from '@/hooks/use-categories';
import { useCreateAd } from '@/hooks/use-ads';
import type { ImageUploadResponse, CreateAdRequest } from '@/types';

// Form schema with dynamic properties support
const adFormSchema = z.object({
  title: z.string().min(3, 'Title must be at least 3 characters').max(100, 'Title too long'),
  description: z.string().min(10, 'Description must be at least 10 characters').max(5000, 'Description too long'),
  price: z.number().min(0, 'Price must be positive').optional().nullable(),
  currency: z.string().default('USD'),
  isPriceNegotiable: z.boolean().default(false),
  contactPhone: z.string().optional(),
  contactEmail: z.string().email().optional().or(z.literal('')),
  location: z.string().optional(),
  city: z.string().optional(),
  country: z.string().optional(),
  categoryId: z.string().uuid('Please select a category'),
  tags: z.string().optional(),
  properties: z.array(z.object({
    categoryPropertyId: z.string().uuid(),
    value: z.string(),
  })).default([]),
});

type AdFormData = z.infer<typeof adFormSchema>;

export default function CreateAdPage() {
  const router = useRouter();
  const [selectedCategoryId, setSelectedCategoryId] = useState<string>('');
  const [uploadedImages, setUploadedImages] = useState<ImageUploadResponse[]>([]);
  
  const { data: categories, isLoading: categoriesLoading } = useCategories();
  const { data: selectedCategory, isLoading: categoryLoading } = useCategory(selectedCategoryId);
  const createAdMutation = useCreateAd();

  const form = useForm<AdFormData>({
    resolver: zodResolver(adFormSchema),
    defaultValues: {
      title: '',
      description: '',
      price: null,
      currency: 'USD',
      isPriceNegotiable: false,
      contactPhone: '',
      contactEmail: '',
      location: '',
      city: '',
      country: '',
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
      console.log('Updated properties for category:', selectedCategory.name, newProperties);
    } else {
      replace([]);
    }
  }, [selectedCategory, replace]);

  const onSubmit = async (data: AdFormData) => {
    try {
      console.log('Form submitted with data:', data);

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
        contactPhone: data.contactPhone || undefined,
        contactEmail: data.contactEmail || undefined,
        location: data.location || undefined,
        city: data.city || undefined,
        country: data.country || undefined,
        categoryId: data.categoryId,
        tags: data.tags || undefined,
        properties: filteredProperties,
        images,
      };

      console.log('API request payload:', createAdRequest);

      await createAdMutation.mutateAsync(createAdRequest);
      
      // Redirect to user ads page on success
      router.push('/dashboard/ads');
    } catch (error) {
      console.error('Error creating ad:', error);
    }
  };

  const isLoading = categoriesLoading || categoryLoading || form.formState.isSubmitting;

  return (
    <div className="max-w-4xl mx-auto space-y-8">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Create New Ad</h1>
        <p className="mt-2 text-gray-600">
          Fill in the details below to create your classified ad
        </p>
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
                  placeholder="Enter a descriptive title for your ad"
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
                  placeholder="Provide a detailed description of your item or service"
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
                {categories?.map((category) => (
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

        {/* Contact Information */}
        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-6">Contact Information</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <FormField
              label="Contact Phone"
              error={form.formState.errors.contactPhone?.message}
            >
              <Input
                type="tel"
                {...form.register('contactPhone')}
                placeholder="+1 (555) 123-4567"
              />
            </FormField>

            <FormField
              label="Contact Email"
              error={form.formState.errors.contactEmail?.message}
            >
              <Input
                type="email"
                {...form.register('contactEmail')}
                placeholder="contact@example.com"
              />
            </FormField>
          </div>
        </Card>

        {/* Location */}
        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-6">Location</h2>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <FormField
              label="Address/Location"
              error={form.formState.errors.location?.message}
            >
              <Input
                {...form.register('location')}
                placeholder="Street address or landmark"
              />
            </FormField>

            <FormField
              label="City"
              error={form.formState.errors.city?.message}
            >
              <Input
                {...form.register('city')}
                placeholder="City"
              />
            </FormField>

            <FormField
              label="Country"
              error={form.formState.errors.country?.message}
            >
              <Input
                {...form.register('country')}
                placeholder="Country"
              />
            </FormField>
          </div>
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
                      
                      {/* Fallback for unknown types */}
                      {!['Text', 'Number', 'Email', 'Phone', 'Url', 'Date', 'Boolean', 'Checkbox', 'Dropdown', 'Radio'].includes(property.propertyTypeName) && (
                        <Input
                          {...form.register(fieldName, {
                            required: property.isRequired ? `${property.displayName} is required` : false,
                          })}
                          placeholder={property.placeholder || `Enter ${property.displayName.toLowerCase()}`}
                        />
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
            disabled={isLoading || createAdMutation.isPending}
          >
            {isLoading || createAdMutation.isPending ? 'Creating...' : 'Create Ad'}
          </Button>
        </div>

        {/* Error Display */}
        {createAdMutation.error && (
          <div className="p-4 bg-red-50 border border-red-200 rounded-md">
            <p className="text-red-800">
              {createAdMutation.error.message || 'Failed to create ad'}
            </p>
          </div>
        )}
      </form>
    </div>
  );
}