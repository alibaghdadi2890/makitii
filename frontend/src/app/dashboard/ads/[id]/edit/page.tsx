'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useForm, FormProvider } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Button } from '@/components/ui/button';
import { Card } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { FormField } from '@/components/forms/form-field';
import { ImageUpload } from '@/components/forms/image-upload';
import { DynamicProperties } from '@/components/forms/dynamic-properties';
import { Spinner } from '@/components/ui/spinner';
import { useCategories, useCategory } from '@/hooks/use-categories';
import { useAd, useUpdateAd } from '@/hooks/use-ads';
import { createAdSchema, type CreateAdFormData } from '@/lib/validations/ad';
import type { ImageUploadResponse, CreateAdRequest } from '@/types';

interface EditAdPageProps {
  params: Promise<{
    id: string;
  }>;
}

export default function EditAdPage({ params }: EditAdPageProps) {
  const router = useRouter();
  const [selectedCategoryId, setSelectedCategoryId] = useState<string>('');
  const [uploadedImages, setUploadedImages] = useState<ImageUploadResponse[]>([]);
  const [resolvedParams, setResolvedParams] = useState<{ id: string } | null>(null);
  
  useEffect(() => {
    params.then(setResolvedParams);
  }, [params]);
  
  const { data: ad, isLoading: adLoading } = useAd(resolvedParams?.id || '');
  const { data: categories, isLoading: categoriesLoading } = useCategories();
  const { data: selectedCategory, isLoading: categoryLoading } = useCategory(selectedCategoryId);
  const updateAdMutation = useUpdateAd();

  // Extract properties from the selected category
  const categoryProperties = selectedCategory?.properties || [];
  const propertiesLoading = categoryLoading;

  const methods = useForm<CreateAdFormData>({
    resolver: zodResolver(createAdSchema),
  });

  const { 
    register, 
    handleSubmit, 
    watch, 
    setValue, 
    reset,
    formState: { errors, isSubmitting } 
  } = methods;

  const watchedCategoryId = watch('categoryId');

  // Load ad data into form when ad is fetched
  useEffect(() => {
    if (ad) {
      reset({
        title: ad.title,
        description: ad.description,
        price: ad.price || null,
        currency: ad.currency || 'USD',
        isPriceNegotiable: ad.isPriceNegotiable || false,
        contactPhone: ad.contactPhone || '',
        contactEmail: ad.contactEmail || '',
        location: ad.location || '',
        city: ad.city || '',
        country: ad.country || '',
        categoryId: ad.categoryId,
        tags: Array.isArray(ad.tags) ? ad.tags.join(', ') : (ad.tags || ''),
      });
      setSelectedCategoryId(ad.categoryId);

      // Convert existing images to upload format
      const existingImages: ImageUploadResponse[] = ad.images?.map((img, index) => ({
        tempId: `existing-${img.id}`,
        originalFileName: img.originalFileName || img.fileName,
        tempFileName: img.fileName,
        contentType: img.contentType || 'image/jpeg',
        fileSize: img.fileSize || 0,
        tempImageUrl: img.imageUrl,
        tempThumbnailUrl: img.thumbnailUrl || img.imageUrl,
        expiresAt: new Date(Date.now() + 24 * 60 * 60 * 1000).toISOString(), // 24 hours from now
      })) || [];
      setUploadedImages(existingImages);
    }
  }, [ad, reset]);

  useEffect(() => {
    if (watchedCategoryId !== selectedCategoryId) {
      setSelectedCategoryId(watchedCategoryId);
    }
  }, [watchedCategoryId, selectedCategoryId]);

  const onSubmit = async (data: CreateAdFormData) => {
    try {
      // Prepare properties data
      const properties = categoryProperties?.map(prop => ({
        categoryPropertyId: prop.id,
        value: (data as CreateAdFormData).properties?.[prop.id] || '',
      })).filter(prop => prop.value) || [];

      // Prepare image metadata
      const images = uploadedImages.map((img, index) => ({
        tempId: img.tempId,
        displayOrder: index,
        isPrimary: index === 0,
        altText: `${data.title} - Image ${index + 1}`,
      }));

      const updateAdRequest: CreateAdRequest = {
        title: data.title,
        description: data.description,
        price: data.price || undefined,
        currency: data.currency || 'USD',
        isPriceNegotiable: data.isPriceNegotiable || false,
        contactPhone: data.contactPhone || undefined,
        contactEmail: data.contactEmail || undefined,
        location: data.location || undefined,
        city: data.city || undefined,
        country: data.country || undefined,
        latitude: data.latitude || undefined,
        longitude: data.longitude || undefined,
        categoryId: data.categoryId,
        tags: data.tags || undefined,
        expiresAt: data.expiresAt?.toISOString() || undefined,
        properties,
        images,
      };

      await updateAdMutation.mutateAsync({ id: params.id, data: updateAdRequest });
      
      // Redirect to user ads page on success
      router.push('/dashboard/ads');
    } catch (error) {
      console.error('Error updating ad:', error);
    }
  };

  const isLoading = adLoading || categoriesLoading || propertiesLoading || isSubmitting;

  if (adLoading) {
    return (
      <div className="flex min-h-96 items-center justify-center">
        <Spinner size="lg" />
      </div>
    );
  }

  if (!ad) {
    return (
      <div className="text-center py-12">
        <h1 className="text-2xl font-bold text-gray-900">Ad not found</h1>
        <p className="mt-2 text-gray-600">The ad you're looking for doesn't exist or you don't have permission to edit it.</p>
        <Button className="mt-4" onClick={() => router.push('/dashboard/ads')}>
          Back to My Ads
        </Button>
      </div>
    );
  }

  return (
    <div className="max-w-4xl mx-auto space-y-8">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Edit Ad</h1>
        <p className="mt-2 text-gray-600">
          Update your classified ad details
        </p>
      </div>

      <FormProvider {...methods}>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-8">
          {/* Basic Information */}
          <Card className="p-6">
            <h2 className="text-lg font-semibold text-gray-900 mb-6">Basic Information</h2>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="md:col-span-2">
                <FormField
                  label="Title"
                  required
                  error={errors.title?.message}
                >
                  <Input
                    {...register('title')}
                    placeholder="Enter a descriptive title for your ad"
                  />
                </FormField>
              </div>

              <div className="md:col-span-2">
                <FormField
                  label="Description"
                  required
                  error={errors.description?.message}
                >
                  <textarea
                    {...register('description')}
                    rows={4}
                    className="block w-full rounded-md border-gray-300 shadow-sm focus:border-blue-300 focus:ring focus:ring-blue-200"
                    placeholder="Provide a detailed description of your item or service"
                  />
                </FormField>
              </div>

              <FormField
                label="Category"
                required
                error={errors.categoryId?.message}
              >
                <select
                  {...register('categoryId')}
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
                error={errors.tags?.message}
                description="Separate tags with commas"
              >
                <Input
                  {...register('tags')}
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
                error={errors.price?.message}
              >
                <Input
                  type="number"
                  step="0.01"
                  {...register('price', { valueAsNumber: true })}
                  placeholder="0.00"
                />
              </FormField>

              <FormField
                label="Currency"
                error={errors.currency?.message}
              >
                <select
                  {...register('currency')}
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
                  error={errors.isPriceNegotiable?.message}
                >
                  <div className="flex items-center space-x-2">
                    <input
                      type="checkbox"
                      {...register('isPriceNegotiable')}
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
                error={errors.contactPhone?.message}
              >
                <Input
                  type="tel"
                  {...register('contactPhone')}
                  placeholder="+1 (555) 123-4567"
                />
              </FormField>

              <FormField
                label="Contact Email"
                error={errors.contactEmail?.message}
              >
                <Input
                  type="email"
                  {...register('contactEmail')}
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
                error={errors.location?.message}
              >
                <Input
                  {...register('location')}
                  placeholder="Street address or landmark"
                />
              </FormField>

              <FormField
                label="City"
                error={errors.city?.message}
              >
                <Input
                  {...register('city')}
                  placeholder="City"
                />
              </FormField>

              <FormField
                label="Country"
                error={errors.country?.message}
              >
                <Input
                  {...register('country')}
                  placeholder="Country"
                />
              </FormField>
            </div>
          </Card>

          {/* Dynamic Properties */}
          {selectedCategoryId && categoryProperties && categoryProperties.length > 0 && (
            <Card className="p-6">
              <DynamicProperties properties={categoryProperties} />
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
              disabled={isSubmitting || updateAdMutation.isPending}
            >
              {isSubmitting || updateAdMutation.isPending ? 'Updating...' : 'Update Ad'}
            </Button>
          </div>

          {/* Error Display */}
          {updateAdMutation.error && (
            <div className="p-4 bg-red-50 border border-red-200 rounded-md">
              <p className="text-red-800">
                {updateAdMutation.error.message || 'Failed to update ad'}
              </p>
            </div>
          )}
        </form>
      </FormProvider>
    </div>
  );
}