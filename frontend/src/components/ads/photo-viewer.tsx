'use client';

import { useState, useEffect, useCallback } from 'react';
import Image from 'next/image';
import { X, ChevronLeft, ChevronRight, Grid3X3 } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { getImageUrl, getThumbnailUrl } from '@/utils/image';
import { useSwipe } from '@/hooks/use-swipe';
import type { AdImage } from '@/types/api';

interface PhotoViewerProps {
  images: AdImage[];
  className?: string;
}

interface PhotoGalleryModalProps {
  images: AdImage[];
  isOpen: boolean;
  onClose: () => void;
  onImageClick: (index: number) => void;
}

interface FullscreenViewerProps {
  images: AdImage[];
  currentIndex: number;
  isOpen: boolean;
  onClose: () => void;
  onPrevious: () => void;
  onNext: () => void;
}

export function PhotoViewer({ images, className = '' }: PhotoViewerProps) {
  const [isGalleryOpen, setIsGalleryOpen] = useState(false);
  const [isFullscreenOpen, setIsFullscreenOpen] = useState(false);
  const [currentImageIndex, setCurrentImageIndex] = useState(0);
  const [imageErrors, setImageErrors] = useState<Set<string>>(new Set());

  // Sort images by displayOrder and isPrimary
  const sortedImages = [...images].sort((a, b) => {
    if (a.isPrimary && !b.isPrimary) return -1;
    if (!a.isPrimary && b.isPrimary) return 1;
    return a.displayOrder - b.displayOrder;
  });

  const handleOpenGallery = () => {
    setIsGalleryOpen(true);
  };

  const handleCloseGallery = () => {
    setIsGalleryOpen(false);
  };

  const handleImageClick = (index: number) => {
    setCurrentImageIndex(index);
    setIsFullscreenOpen(true);
    setIsGalleryOpen(false);
  };

  const handleCloseFullscreen = () => {
    setIsFullscreenOpen(false);
    setIsGalleryOpen(true);
  };

  const handleNextImage = () => {
    setCurrentImageIndex((prev) => (prev + 1) % sortedImages.length);
  };

  const handlePreviousImage = () => {
    setCurrentImageIndex((prev) => (prev - 1 + sortedImages.length) % sortedImages.length);
  };

  const handleImageError = useCallback((imageId: string) => {
    setImageErrors(prev => new Set(prev).add(imageId));
  }, []);

  const isImageError = (imageId: string) => imageErrors.has(imageId);

  if (!sortedImages.length) {
    return (
      <div className={`aspect-[4/3] bg-gray-200 rounded-lg flex items-center justify-center ${className}`}>
        <div className="text-center text-gray-500">
          <Grid3X3 className="mx-auto h-12 w-12 mb-2 opacity-50" />
          <p>No images available</p>
        </div>
      </div>
    );
  }

  const mainImage = sortedImages[0];
  const sideImages = sortedImages.slice(1, 3); // Show up to 2 side images

  return (
    <>
      <div className={`${className}`}>
        {/* Desktop Layout */}
        <div className="hidden sm:block">
          <div className="grid grid-cols-3 gap-2 h-96">
            {/* Main Image - Takes up 2 columns */}
            <div className="col-span-2 relative rounded-lg overflow-hidden bg-gray-100">
              {!isImageError(mainImage.id) ? (
                <Image
                  src={getImageUrl(mainImage.imageUrl) || mainImage.imageUrl}
                  alt={mainImage.altText || 'Product image'}
                  fill
                  className="object-cover cursor-pointer hover:scale-105 transition-transform duration-300"
                  onClick={() => handleImageClick(0)}
                  onError={() => handleImageError(mainImage.id)}
                  priority
                />
              ) : (
                <div className="w-full h-full flex items-center justify-center cursor-pointer text-gray-400" onClick={() => handleImageClick(0)}>
                  <div className="text-center">
                    <Grid3X3 className="mx-auto h-8 w-8 mb-2 opacity-50" />
                    <p className="text-sm">Image unavailable</p>
                  </div>
                </div>
              )}
              {/* Image counter overlay */}
              <div className="absolute top-2 right-2 bg-black bg-opacity-50 text-white px-2 py-1 rounded text-xs">
                1 / {sortedImages.length}
              </div>
            </div>

            {/* Side Images - Takes up 1 column, stacked vertically */}
            <div className="col-span-1 flex flex-col gap-2">
              {sideImages.map((image, index) => (
                <div 
                  key={image.id} 
                  className="flex-1 relative rounded-lg overflow-hidden bg-gray-100 cursor-pointer group"
                  onClick={() => handleImageClick(index + 1)}
                >
                  <Image
                    src={getThumbnailUrl(image.imageUrl, image.thumbnailUrl) || getImageUrl(image.imageUrl) || image.imageUrl}
                    alt={image.altText || `Product image ${index + 2}`}
                    fill
                    className="object-cover group-hover:scale-105 transition-transform duration-300"
                  />
                  {/* Image counter overlay */}
                  <div className="absolute top-1 right-1 bg-black bg-opacity-50 text-white px-1.5 py-0.5 rounded text-xs">
                    {index + 2}
                  </div>
                </div>
              ))}
              
              {/* Show more button if there are more than 3 images */}
              {sortedImages.length > 3 && (
                <div className="flex-1 bg-gray-800 bg-opacity-75 rounded-lg flex items-center justify-center relative overflow-hidden cursor-pointer" onClick={handleOpenGallery}>
                  {sideImages.length < 2 && sortedImages[2] && (
                    <Image
                      src={getThumbnailUrl(sortedImages[2].imageUrl, sortedImages[2].thumbnailUrl) || getImageUrl(sortedImages[2].imageUrl) || sortedImages[2].imageUrl}
                      alt="More images"
                      fill
                      className="object-cover opacity-30"
                    />
                  )}
                  <div className="absolute inset-0 bg-black bg-opacity-50 flex items-center justify-center">
                    <div className="text-center text-white">
                      <Grid3X3 className="mx-auto h-6 w-6 mb-1" />
                      <p className="text-xs">+{sortedImages.length - 2}</p>
                      <p className="text-xs">more</p>
                    </div>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>

        {/* Mobile Layout */}
        <div className="sm:hidden">
          <div className="aspect-[4/3] relative rounded-lg overflow-hidden bg-gray-100 mb-3">
            <Image
              src={getImageUrl(mainImage.imageUrl) || mainImage.imageUrl}
              alt={mainImage.altText || 'Product image'}
              fill
              className="object-cover cursor-pointer"
              onClick={() => handleImageClick(0)}
              priority
            />
            {/* Image counter overlay */}
            <div className="absolute top-2 right-2 bg-black bg-opacity-50 text-white px-2 py-1 rounded text-xs">
              1 / {sortedImages.length}
            </div>
          </div>
          
          {/* Thumbnail Strip for Mobile */}
          {sideImages.length > 0 && (
            <div className="flex gap-2 overflow-x-auto pb-2">
              {sideImages.slice(0, 4).map((image, index) => (
                <div 
                  key={image.id}
                  className="flex-shrink-0 w-16 h-16 relative rounded overflow-hidden bg-gray-100 cursor-pointer"
                  onClick={() => handleImageClick(index + 1)}
                >
                  <Image
                    src={getThumbnailUrl(image.imageUrl, image.thumbnailUrl) || getImageUrl(image.imageUrl) || image.imageUrl}
                    alt={image.altText || `Product image ${index + 2}`}
                    fill
                    className="object-cover"
                  />
                  <div className="absolute bottom-0 right-0 bg-black bg-opacity-50 text-white px-1 text-xs leading-none">
                    {index + 2}
                  </div>
                </div>
              ))}
              {sortedImages.length > 5 && (
                <div 
                  className="flex-shrink-0 w-16 h-16 bg-gray-800 bg-opacity-75 rounded flex items-center justify-center cursor-pointer"
                  onClick={handleOpenGallery}
                >
                  <div className="text-center text-white text-xs">
                    +{sortedImages.length - 5}
                  </div>
                </div>
              )}
            </div>
          )}
        </div>

        {/* See All Photos Button */}
        <div className="mt-4">
          <Button 
            variant="outline" 
            onClick={handleOpenGallery}
            className="w-full flex items-center justify-center gap-2"
          >
            <Grid3X3 className="h-4 w-4" />
            See {sortedImages.length} photos
          </Button>
        </div>
      </div>

      {/* Gallery Modal */}
      <PhotoGalleryModal
        images={sortedImages}
        isOpen={isGalleryOpen}
        onClose={handleCloseGallery}
        onImageClick={handleImageClick}
      />

      {/* Fullscreen Viewer */}
      <FullscreenViewer
        images={sortedImages}
        currentIndex={currentImageIndex}
        isOpen={isFullscreenOpen}
        onClose={handleCloseFullscreen}
        onPrevious={handlePreviousImage}
        onNext={handleNextImage}
      />
    </>
  );
}

function PhotoGalleryModal({ images, isOpen, onClose, onImageClick }: PhotoGalleryModalProps) {
  const handleKeyDown = useCallback((e: KeyboardEvent) => {
    if (!isOpen) return;
    
    if (e.key === 'Escape') {
      onClose();
    }
  }, [isOpen, onClose]);

  useEffect(() => {
    if (isOpen) {
      document.body.style.overflow = 'hidden';
      document.addEventListener('keydown', handleKeyDown);
    } else {
      document.body.style.overflow = 'unset';
      document.removeEventListener('keydown', handleKeyDown);
    }

    return () => {
      document.body.style.overflow = 'unset';
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [isOpen, handleKeyDown]);

  if (!isOpen) return null;

  return (
    <div 
      className="fixed inset-0 z-50 bg-black bg-opacity-75 flex items-center justify-center p-2 sm:p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="gallery-title"
    >
      {/* Backdrop */}
      <div 
        className="absolute inset-0"
        onClick={onClose}
        aria-label="Close gallery"
      />
      
      {/* Modal Content */}
      <div className="relative bg-white rounded-lg max-w-6xl w-full max-h-[95vh] sm:max-h-[90vh] overflow-hidden animate-in fade-in duration-300">
        {/* Header */}
        <div className="flex items-center justify-between p-3 sm:p-4 border-b">
          <h2 id="gallery-title" className="text-base sm:text-lg font-semibold">All Photos ({images.length})</h2>
          <Button
            variant="ghost"
            size="sm"
            onClick={onClose}
            className="p-2"
            aria-label="Close gallery"
            title="Close gallery (Escape)"
          >
            <X className="h-4 w-4" />
          </Button>
        </div>

        {/* Gallery Grid */}
        <div className="p-3 sm:p-4 overflow-y-auto max-h-[calc(95vh-70px)] sm:max-h-[calc(90vh-80px)]">
          <div className="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5 gap-2 sm:gap-4">
            {images.map((image, index) => (
              <button
                key={image.id}
                className="aspect-square relative rounded-lg overflow-hidden bg-gray-100 cursor-pointer group hover:shadow-lg transition-all duration-300 focus:ring-2 focus:ring-blue-500 focus:outline-none"
                onClick={() => onImageClick(index)}
                aria-label={`View image ${index + 1}: ${image.altText || 'Photo'}`}
                title={`View image ${index + 1}${image.altText ? `: ${image.altText}` : ''}`}
              >
                <Image
                  src={getThumbnailUrl(image.imageUrl, image.thumbnailUrl) || getImageUrl(image.imageUrl) || image.imageUrl}
                  alt={image.altText || `Photo ${index + 1}`}
                  fill
                  className="object-cover group-hover:scale-105 transition-transform duration-300"
                  sizes="(max-width: 640px) 50vw, (max-width: 768px) 33vw, (max-width: 1024px) 25vw, 20vw"
                />
                {/* Image number overlay */}
                <div className="absolute top-1 left-1 sm:top-2 sm:left-2 bg-black bg-opacity-50 text-white px-1.5 py-0.5 sm:px-2 sm:py-1 rounded text-xs">
                  {index + 1}
                </div>
                {/* Primary badge */}
                {image.isPrimary && (
                  <div className="absolute top-1 right-1 sm:top-2 sm:right-2 bg-blue-600 text-white px-1.5 py-0.5 sm:px-2 sm:py-1 rounded text-xs">
                    Main
                  </div>
                )}
                {/* Hover overlay */}
                <div className="absolute inset-0 bg-black bg-opacity-0 group-hover:bg-opacity-10 transition-opacity duration-300" />
              </button>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

function FullscreenViewer({ images, currentIndex, isOpen, onClose, onPrevious, onNext }: FullscreenViewerProps) {
  const [isLoading, setIsLoading] = useState(true);

  // Swipe gesture support
  const swipeRef = useSwipe({
    onSwipedLeft: onNext,
    onSwipedRight: onPrevious,
    onSwipedUp: onClose,
    delta: 30,
    preventDefaultTouchmoveEvent: true
  });

  const handleKeyDown = useCallback((e: KeyboardEvent) => {
    if (!isOpen) return;
    
    switch (e.key) {
      case 'Escape':
        onClose();
        break;
      case 'ArrowLeft':
      case 'ArrowUp':
        e.preventDefault();
        onPrevious();
        break;
      case 'ArrowRight':
      case 'ArrowDown':
        e.preventDefault();
        onNext();
        break;
      case ' ': // Spacebar
        e.preventDefault();
        onNext();
        break;
      case 'Home':
        e.preventDefault();
        // Go to first image if not already there
        if (currentIndex > 0) {
          // This would require additional logic to jump to first image
        }
        break;
      case 'End':
        e.preventDefault();
        // Go to last image if not already there
        if (currentIndex < images.length - 1) {
          // This would require additional logic to jump to last image
        }
        break;
    }
  }, [isOpen, onClose, onPrevious, onNext, currentIndex, images.length]);

  useEffect(() => {
    if (isOpen) {
      document.body.style.overflow = 'hidden';
      document.addEventListener('keydown', handleKeyDown);
      
      // Prevent scroll on mobile when fullscreen is open
      document.body.style.position = 'fixed';
      document.body.style.width = '100%';
    } else {
      document.body.style.overflow = 'unset';
      document.body.style.position = 'unset';
      document.body.style.width = 'unset';
      document.removeEventListener('keydown', handleKeyDown);
    }

    return () => {
      document.body.style.overflow = 'unset';
      document.body.style.position = 'unset';
      document.body.style.width = 'unset';
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [isOpen, handleKeyDown]);

  if (!isOpen) return null;

  const currentImage = images[currentIndex];

  return (
    <div 
      ref={swipeRef}
      className="fixed inset-0 z-50 bg-black flex items-center justify-center animate-in fade-in duration-300"
      role="dialog"
      aria-modal="true"
      aria-label={`Image ${currentIndex + 1} of ${images.length}: ${currentImage.altText || 'Photo'}`}
      tabIndex={-1}
    >
      {/* Backdrop */}
      <div 
        className="absolute inset-0"
        onClick={onClose}
        aria-label="Close fullscreen viewer"
      />
      
      {/* Navigation Controls */}
      <div className="absolute inset-0 flex items-center justify-between pointer-events-none">
        <Button
          variant="ghost"
          size="lg"
          onClick={onPrevious}
          className="ml-2 sm:ml-4 bg-black bg-opacity-50 text-white hover:bg-opacity-75 pointer-events-auto transition-all duration-200 focus:ring-2 focus:ring-white focus:ring-opacity-50"
          disabled={images.length <= 1}
          aria-label="Previous image"
          title="Previous image (Arrow Left)"
        >
          <ChevronLeft className="h-5 w-5 sm:h-6 sm:w-6" />
        </Button>
        
        <Button
          variant="ghost"
          size="lg"
          onClick={onNext}
          className="mr-2 sm:mr-4 bg-black bg-opacity-50 text-white hover:bg-opacity-75 pointer-events-auto transition-all duration-200 focus:ring-2 focus:ring-white focus:ring-opacity-50"
          disabled={images.length <= 1}
          aria-label="Next image"
          title="Next image (Arrow Right)"
        >
          <ChevronRight className="h-5 w-5 sm:h-6 sm:w-6" />
        </Button>
      </div>

      {/* Close Button */}
      <Button
        variant="ghost"
        size="lg"
        onClick={onClose}
        className="absolute top-2 right-2 sm:top-4 sm:right-4 bg-black bg-opacity-50 text-white hover:bg-opacity-75 z-10 transition-all duration-200 focus:ring-2 focus:ring-white focus:ring-opacity-50"
        aria-label="Close fullscreen viewer"
        title="Close (Escape)"
      >
        <X className="h-5 w-5 sm:h-6 sm:w-6" />
      </Button>

      {/* Image Counter */}
      <div className="absolute top-2 left-2 sm:top-4 sm:left-4 bg-black bg-opacity-50 text-white px-2 py-1 sm:px-3 sm:py-2 rounded text-xs sm:text-sm z-10">
        {currentIndex + 1} / {images.length}
      </div>

      {/* Image Info */}
      {currentImage.altText && (
        <div className="absolute bottom-2 left-2 right-2 sm:bottom-4 sm:left-4 sm:right-4 bg-black bg-opacity-50 text-white px-2 py-1 sm:px-3 sm:py-2 rounded text-xs sm:text-sm z-10 text-center">
          {currentImage.altText}
        </div>
      )}

      {/* Main Image Container */}
      <div className="relative w-full h-full flex items-center justify-center p-4 sm:p-8 md:p-12">
        {isLoading && (
          <div className="absolute inset-0 flex items-center justify-center">
            <div className="animate-spin rounded-full h-8 w-8 sm:h-12 sm:w-12 border-b-2 border-white"></div>
          </div>
        )}
        <div className="relative max-w-full max-h-full">
          <Image
            src={getImageUrl(currentImage.imageUrl) || currentImage.imageUrl}
            alt={currentImage.altText || `Photo ${currentIndex + 1} of ${images.length}`}
            width={1200}
            height={800}
            className="max-w-full max-h-full object-contain select-none"
            onLoad={() => setIsLoading(false)}
            onLoadStart={() => setIsLoading(true)}
            priority
            draggable={false}
          />
        </div>
      </div>

      {/* Mobile Hint */}
      <div className="absolute bottom-16 left-1/2 transform -translate-x-1/2 text-white text-xs bg-black bg-opacity-50 px-3 py-1 rounded sm:hidden opacity-75">
        Swipe or tap sides to navigate
      </div>

      {/* Touch/Swipe Areas for Mobile (fallback) */}
      <div
        className="absolute left-0 top-0 w-20 h-full cursor-pointer sm:hidden"
        onClick={onPrevious}
        aria-label="Previous image"
      />
      <div
        className="absolute right-0 top-0 w-20 h-full cursor-pointer sm:hidden"
        onClick={onNext}
        aria-label="Next image"
      />
    </div>
  );
}