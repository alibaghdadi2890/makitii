'use client';

import { useState, useRef } from 'react';
import Image from 'next/image';
import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { useImageUpload, useDeleteTempImage } from '@/hooks/use-image-upload';
import type { ImageUploadResponse } from '@/types';
import { getImageUrl } from '@/utils/image';

interface ImageUploadProps {
  images: ImageUploadResponse[];
  onImagesChange: (images: ImageUploadResponse[]) => void;
  maxImages?: number;
  className?: string;
}

export function ImageUpload({ 
  images, 
  onImagesChange, 
  maxImages = 5,
  className = ''
}: ImageUploadProps) {
  const fileInputRef = useRef<HTMLInputElement>(null);
  const uploadMutation = useImageUpload();
  const deleteMutation = useDeleteTempImage();

  const handleFileSelect = (event: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(event.target.files || []);
    
    for (const file of files) {
      if (images.length >= maxImages) {
        alert(`Maximum ${maxImages} images allowed`);
        break;
      }

      // Check file type
      if (!file.type.startsWith('image/')) {
        alert('Please select only image files');
        continue;
      }

      // Check file size (5MB limit)
      if (file.size > 5 * 1024 * 1024) {
        alert('Image size must be less than 5MB');
        continue;
      }

      uploadMutation.mutate(file, {
        onSuccess: (uploadedImage) => {
          onImagesChange([...images, uploadedImage]);
        },
        onError: (error) => {
          console.error('Upload error:', error);
          alert(error.message || 'Failed to upload image');
        },
      });
    }

    // Reset input
    if (fileInputRef.current) {
      fileInputRef.current.value = '';
    }
  };

  const handleRemoveImage = (tempId: string) => {
    deleteMutation.mutate(tempId, {
      onSuccess: () => {
        onImagesChange(images.filter(img => img.tempId !== tempId));
      },
      onError: (error) => {
        console.error('Delete error:', error);
        // Still remove from UI even if API call fails
        onImagesChange(images.filter(img => img.tempId !== tempId));
      },
    });
  };

  const handleMakePrimary = (tempId: string) => {
    const updatedImages = images.map((img, index) => ({
      ...img,
      isPrimary: img.tempId === tempId,
      displayOrder: img.tempId === tempId ? 0 : index + 1
    }));
    onImagesChange(updatedImages);
  };

  return (
    <div className={`space-y-4 ${className}`}>
      {/* Upload Button */}
      <div>
        <input
          ref={fileInputRef}
          type="file"
          multiple
          accept="image/*"
          onChange={handleFileSelect}
          className="hidden"
        />
        <Button
          type="button"
          variant="outline"
          onClick={() => fileInputRef.current?.click()}
          disabled={images.length >= maxImages || uploadMutation.isPending}
          className="w-full"
        >
          {uploadMutation.isPending ? (
            <>
              <Spinner size="sm" className="mr-2" />
              Uploading...
            </>
          ) : (
            `Add Images (${images.length}/${maxImages})`
          )}
        </Button>
        <p className="mt-1 text-sm text-gray-500">
          Upload up to {maxImages} images. Maximum 5MB per image.
        </p>
      </div>

      {/* Image Grid */}
      {images.length > 0 && (
        <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-4">
          {images.map((image, index) => (
            <div key={image.tempId} className="relative group">
              <div className="aspect-square relative overflow-hidden rounded-lg border-2 border-gray-200">
                <Image
                  src={getImageUrl(image.tempThumbnailUrl || image.tempImageUrl)}
                  alt={image.originalFileName}
                  fill
                  className="object-cover"
                />
                
                {/* Primary badge */}
                {index === 0 && (
                  <div className="absolute top-2 left-2 bg-blue-500 text-white text-xs px-2 py-1 rounded">
                    Primary
                  </div>
                )}

                {/* Action buttons */}
                <div className="absolute inset-0 bg-black bg-opacity-50 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center space-x-2">
                  {index !== 0 && (
                    <Button
                      type="button"
                      size="sm"
                      variant="outline"
                      onClick={() => handleMakePrimary(image.tempId)}
                      className="bg-white text-black hover:bg-gray-100"
                    >
                      Make Primary
                    </Button>
                  )}
                  <Button
                    type="button"
                    size="sm"
                    variant="outline"
                    onClick={() => handleRemoveImage(image.tempId)}
                    disabled={deleteMutation.isPending}
                    className="bg-red-500 text-white hover:bg-red-600"
                  >
                    {deleteMutation.isPending ? (
                      <Spinner size="sm" />
                    ) : (
                      'Remove'
                    )}
                  </Button>
                </div>
              </div>
              
              {/* File name */}
              <p className="mt-1 text-xs text-gray-500 truncate">
                {image.originalFileName}
              </p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}