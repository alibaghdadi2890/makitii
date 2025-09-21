'use client';

import { PhotoViewer } from './photo-viewer';
import type { AdImage } from '@/types/api';

// Demo component to showcase the PhotoViewer functionality
export function PhotoViewerDemo() {
  // Sample image data - replace with real data from your API
  const sampleImages: AdImage[] = [
    {
      id: '1',
      fileName: 'main-image.jpg',
      imageUrl: 'https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=800&q=80',
      thumbnailUrl: 'https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=300&q=80',
      isPrimary: true,
      displayOrder: 1,
      altText: 'Beautiful modern living room with comfortable seating',
    },
    {
      id: '2',
      fileName: 'image-2.jpg', 
      imageUrl: 'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800&q=80',
      thumbnailUrl: 'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=300&q=80',
      isPrimary: false,
      displayOrder: 2,
      altText: 'Stylish kitchen with modern appliances',
    },
    {
      id: '3',
      fileName: 'image-3.jpg',
      imageUrl: 'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800&q=80',
      thumbnailUrl: 'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=300&q=80',
      isPrimary: false,
      displayOrder: 3,
      altText: 'Cozy bedroom with natural lighting',
    },
    {
      id: '4',
      fileName: 'image-4.jpg',
      imageUrl: 'https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800&q=80',
      thumbnailUrl: 'https://images.unsplash.com/photo-1484154218962-a197022b5858?w=300&q=80',
      isPrimary: false,
      displayOrder: 4,
      altText: 'Elegant bathroom with marble finishes',
    },
    {
      id: '5',
      fileName: 'image-5.jpg',
      imageUrl: 'https://images.unsplash.com/photo-1449844908441-8829872d2607?w=800&q=80',
      thumbnailUrl: 'https://images.unsplash.com/photo-1449844908441-8829872d2607?w=300&q=80',
      isPrimary: false,
      displayOrder: 5,
      altText: 'Spacious dining area with modern furniture',
    },
    {
      id: '6',
      fileName: 'image-6.jpg',
      imageUrl: 'https://images.unsplash.com/photo-1493663284031-b7e3aaa4b7a0?w=800&q=80',
      thumbnailUrl: 'https://images.unsplash.com/photo-1493663284031-b7e3aaa4b7a0?w=300&q=80',
      isPrimary: false,
      displayOrder: 6,
      altText: 'Home office space with great natural light',
    },
  ];

  return (
    <div className="max-w-4xl mx-auto p-4">
      <h1 className="text-2xl font-bold mb-6">Photo Viewer Component Demo</h1>
      
      <div className="mb-8">
        <h2 className="text-lg font-semibold mb-4">Features Demonstrated:</h2>
        <ul className="list-disc list-inside space-y-2 text-gray-700">
          <li><strong>Main Layout:</strong> Large main image with smaller side images</li>
          <li><strong>Responsive Design:</strong> Different layouts for desktop and mobile</li>
          <li><strong>Gallery Modal:</strong> Click "See X photos" to view all images in a grid</li>
          <li><strong>Fullscreen Viewer:</strong> Click any image to open fullscreen mode</li>
          <li><strong>Navigation:</strong> Use arrow keys, click buttons, or swipe on mobile</li>
          <li><strong>Accessibility:</strong> Full keyboard navigation and screen reader support</li>
          <li><strong>Mobile Gestures:</strong> Swipe left/right to navigate, swipe up to close</li>
        </ul>
      </div>

      <div className="border border-gray-200 rounded-lg p-4">
        <h3 className="font-medium mb-4">Interactive Photo Viewer:</h3>
        <PhotoViewer images={sampleImages} />
      </div>

      <div className="mt-8 p-4 bg-gray-50 rounded-lg">
        <h3 className="font-medium mb-2">Usage:</h3>
        <pre className="text-sm text-gray-700 overflow-x-auto">
{`import { PhotoViewer } from '@/components/ads/photo-viewer';
import type { AdImage } from '@/types/api';

function MyComponent() {
  const images: AdImage[] = [
    {
      id: '1',
      fileName: 'image.jpg',
      imageUrl: '/path/to/image.jpg',
      thumbnailUrl: '/path/to/thumbnail.jpg',
      isPrimary: true,
      displayOrder: 1,
      altText: 'Description of the image'
    },
    // ... more images
  ];

  return (
    <PhotoViewer images={images} className="mb-6" />
  );
}`}
        </pre>
      </div>
    </div>
  );
}