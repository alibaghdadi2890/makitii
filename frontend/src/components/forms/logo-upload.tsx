'use client';

import { useState, useRef } from 'react';
import Image from 'next/image';
import { Upload, X, Building2 } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { useImageUpload, useDeleteTempImage } from '@/hooks/use-image-upload';
import type { ImageUploadResponse } from '@/types';
import { getImageUrl } from '@/utils/image';

interface LogoUploadProps {
  currentLogoUrl?: string;
  uploadedLogo?: ImageUploadResponse;
  onLogoChange: (logo: ImageUploadResponse | null) => void;
  className?: string;
  size?: 'sm' | 'md' | 'lg';
}

export function LogoUpload({ 
  currentLogoUrl,
  uploadedLogo, 
  onLogoChange, 
  className = '',
  size = 'md'
}: LogoUploadProps) {
  const fileInputRef = useRef<HTMLInputElement>(null);
  const uploadMutation = useImageUpload();
  const deleteMutation = useDeleteTempImage();

  const sizeClasses = {
    sm: 'w-16 h-16',
    md: 'w-24 h-24',
    lg: 'w-32 h-32'
  };

  const handleFileSelect = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;

    // Check file type
    if (!file.type.startsWith('image/')) {
      alert('Please select an image file');
      return;
    }

    // Check file size (2MB limit for logos)
    if (file.size > 2 * 1024 * 1024) {
      alert('Logo size must be less than 2MB');
      return;
    }

    // Check image dimensions (optional, but recommended for logos)
    const img = new window.Image();
    img.onload = () => {
      // Recommend square images for logos
      if (Math.abs(img.width - img.height) > img.width * 0.2) {
        const proceed = confirm('For best results, logos should be square. Continue anyway?');
        if (!proceed) return;
      }

      uploadMutation.mutate(file, {
        onSuccess: (uploadedImage) => {
          onLogoChange(uploadedImage);
        },
        onError: (error) => {
          console.error('Logo upload error:', error);
          alert(error.message || 'Failed to upload logo');
        },
      });
    };

    img.onerror = () => {
      alert('Invalid image file');
    };

    img.src = URL.createObjectURL(file);

    // Reset input
    if (fileInputRef.current) {
      fileInputRef.current.value = '';
    }
  };

  const handleRemoveLogo = () => {
    if (uploadedLogo) {
      deleteMutation.mutate(uploadedLogo.tempId, {
        onSuccess: () => {
          onLogoChange(null);
        },
        onError: (error) => {
          console.error('Delete error:', error);
          // Still remove from UI even if API call fails
          onLogoChange(null);
        },
      });
    } else {
      onLogoChange(null);
    }
  };

  const displayLogo = uploadedLogo ? getImageUrl(uploadedLogo.tempThumbnailUrl || uploadedLogo.tempImageUrl) : getImageUrl(currentLogoUrl);

  return (
    <div className={`space-y-4 ${className}`}>
      <div className="flex items-start space-x-4">
        {/* Logo Preview */}
        <div className={`${sizeClasses[size]} flex-shrink-0`}>
          {displayLogo ? (
            <div className="relative group">
              <div className={`${sizeClasses[size]} relative overflow-hidden rounded-lg border-2 border-gray-200`}>
                <Image
                  src={displayLogo}
                  alt="Organization logo"
                  fill
                  className="object-contain"
                />
                
                {/* Remove button overlay */}
                <div className="absolute inset-0 bg-black bg-opacity-50 opacity-0 group-hover:opacity-100 transition-opacity flex items-center justify-center">
                  <Button
                    type="button"
                    size="sm"
                    variant="outline"
                    onClick={handleRemoveLogo}
                    disabled={deleteMutation.isPending}
                    className="bg-red-500 text-white hover:bg-red-600 p-1"
                  >
                    {deleteMutation.isPending ? (
                      <Spinner size="sm" />
                    ) : (
                      <X className="w-3 h-3" />
                    )}
                  </Button>
                </div>
              </div>
            </div>
          ) : (
            <div className={`${sizeClasses[size]} border-2 border-dashed border-gray-300 rounded-lg flex items-center justify-center bg-gray-50`}>
              <Building2 className="w-8 h-8 text-gray-400" />
            </div>
          )}
        </div>

        {/* Upload Controls */}
        <div className="flex-1">
          <input
            ref={fileInputRef}
            type="file"
            accept="image/*"
            onChange={handleFileSelect}
            className="hidden"
          />
          
          <div className="space-y-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => fileInputRef.current?.click()}
              disabled={uploadMutation.isPending}
              className="flex items-center space-x-2"
            >
              {uploadMutation.isPending ? (
                <>
                  <Spinner size="sm" />
                  <span>Uploading...</span>
                </>
              ) : (
                <>
                  <Upload className="w-4 h-4" />
                  <span>{displayLogo ? 'Change Logo' : 'Upload Logo'}</span>
                </>
              )}
            </Button>
            
            <div className="text-xs text-gray-500 space-y-1">
              <p>• PNG, JPG, or WebP format</p>
              <p>• Maximum 2MB file size</p>
              <p>• Square images work best</p>
              <p>• Recommended: 200x200px or larger</p>
            </div>
          </div>
        </div>
      </div>

      {/* Upload Progress/Error */}
      {uploadMutation.error && (
        <div className="text-sm text-red-600 bg-red-50 border border-red-200 rounded-lg p-2">
          {uploadMutation.error.message || 'Failed to upload logo'}
        </div>
      )}
    </div>
  );
}