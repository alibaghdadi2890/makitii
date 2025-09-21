# PhotoViewer Component

A comprehensive, responsive photo viewer component designed for classified ads, mimicking the behavior of popular platforms like OLX or car listing websites.

## Features

### 🖼️ Main Listing Layout
- **Large Main Image**: Primary image displayed prominently on the left
- **Side Thumbnails**: Up to 2 smaller images stacked vertically on the right
- **Image Counters**: Each image shows its position in the sequence
- **"See X Photos" Button**: Opens gallery modal with all images

### 📱 Responsive Design
- **Desktop Layout**: Grid-based layout with main + side images
- **Mobile Layout**: Stacked layout with thumbnail strip
- **Adaptive**: Automatically adjusts based on screen size
- **Touch-Friendly**: Optimized for mobile interactions

### 🖼️ Gallery Modal (Lightbox)
- **Grid View**: All images displayed in a responsive grid
- **Thumbnail Preview**: Quick overview of all available images
- **Primary Badge**: Main image clearly marked
- **Click to View**: Any image can be clicked to open fullscreen

### 🔍 Fullscreen Viewer
- **Full Image Display**: High-quality image viewing experience
- **Navigation Controls**: Previous/Next buttons with smooth transitions
- **Image Counter**: Shows current position (e.g., "3 / 12")
- **Close Button**: Easy exit from fullscreen mode

### ⌨️ Keyboard Navigation
- **Arrow Keys**: Navigate between images (Left/Right, Up/Down)
- **Escape**: Close modals and return to previous view
- **Spacebar**: Advance to next image
- **Home/End**: Jump to first/last image (future enhancement)

### 📱 Touch & Swipe Support
- **Swipe Navigation**: Left/right swipes change images
- **Swipe to Close**: Upward swipe closes fullscreen viewer
- **Touch Areas**: Mobile-friendly touch zones for navigation
- **Gesture Hints**: Visual indicators for mobile users

### ♿ Accessibility Features
- **ARIA Labels**: Proper labeling for screen readers
- **Keyboard Focus**: Full keyboard navigation support
- **Alt Text**: Descriptive alternative text for images
- **Role Attributes**: Proper dialog and modal roles
- **Focus Management**: Logical tab order and focus trapping

### 🎨 Smooth Animations
- **Fade Transitions**: Smooth modal open/close animations
- **Image Scaling**: Hover effects with scale animations
- **Loading States**: Animated loading indicators
- **Slide Transitions**: Smooth navigation between images

## Usage

### Basic Implementation

```tsx
import { PhotoViewer } from '@/components/ads/photo-viewer';
import type { AdImage } from '@/types/api';

function MyAdDetailsPage() {
  const images: AdImage[] = [
    {
      id: '1',
      fileName: 'main-image.jpg',
      imageUrl: '/images/main-image.jpg',
      thumbnailUrl: '/images/thumbnails/main-image.jpg',
      isPrimary: true,
      displayOrder: 1,
      altText: 'Beautiful living room with modern furniture'
    },
    // ... more images
  ];

  return (
    <div className="max-w-4xl mx-auto">
      <PhotoViewer images={images} className="mb-6" />
      {/* Rest of your content */}
    </div>
  );
}
```

### Props

| Prop | Type | Required | Description |
|------|------|----------|-------------|
| `images` | `AdImage[]` | Yes | Array of image objects |
| `className` | `string` | No | Additional CSS classes |

### AdImage Interface

```typescript
interface AdImage {
  id: string;                    // Unique identifier
  fileName: string;              // Original filename
  imageUrl: string;              // Full-size image URL
  thumbnailUrl?: string;         // Thumbnail URL (optional)
  isPrimary: boolean;            // Is this the main image?
  displayOrder: number;          // Display order (lower = earlier)
  altText?: string;              // Alt text for accessibility
}
```

## Architecture

### Component Structure

```
PhotoViewer
├── Main Layout (Desktop/Mobile)
├── PhotoGalleryModal
│   ├── Header with close button
│   ├── Responsive image grid
│   └── Individual image buttons
└── FullscreenViewer
    ├── Navigation controls
    ├── Image counter
    ├── Touch/swipe handlers
    └── Main image display
```

### Dependencies

- **React**: Hooks (useState, useEffect, useCallback)
- **Next.js**: Image component for optimization
- **Lucide Icons**: UI icons (X, ChevronLeft, ChevronRight, Grid3X3)
- **Custom Hooks**: useSwipe for touch gesture support
- **Utilities**: Image URL helpers from utils/image

## Browser Support

- ✅ **Desktop**: Chrome, Firefox, Safari, Edge
- ✅ **Mobile**: iOS Safari, Chrome Mobile, Samsung Browser
- ✅ **Touch Devices**: Full gesture support
- ✅ **Keyboard Navigation**: Complete keyboard accessibility

## Performance Optimizations

### Image Loading
- **Lazy Loading**: Non-critical images loaded on demand
- **Priority Loading**: Main image loads with priority
- **Thumbnail Fallback**: Uses thumbnails when available
- **Error Handling**: Graceful fallback for failed image loads

### Memory Management
- **Component Unmounting**: Proper cleanup of event listeners
- **Body Scroll Management**: Prevents background scrolling
- **State Cleanup**: Resets state when components unmount

### Network Efficiency
- **Image Sizes**: Responsive image sizing with Next.js
- **Thumbnail Usage**: Smaller images for grid views
- **Progressive Loading**: Images load as needed

## Customization

### Styling
The component uses Tailwind CSS classes. You can customize:

- **Colors**: Modify overlay and button colors
- **Sizes**: Adjust grid dimensions and spacing
- **Animations**: Change transition durations and effects
- **Breakpoints**: Modify responsive behavior

### Layout Options
```tsx
// Different aspect ratios
<PhotoViewer images={images} className="aspect-[16/9]" />

// Custom grid heights
<PhotoViewer images={images} className="h-[500px]" />
```

## Future Enhancements

- [ ] **Zoom Functionality**: Pinch-to-zoom in fullscreen
- [ ] **Image Metadata**: Display EXIF data and file info
- [ ] **Social Sharing**: Share specific images
- [ ] **Print Support**: Print-friendly image layouts
- [ ] **Slideshow Mode**: Auto-advance through images
- [ ] **Comparison View**: Side-by-side image comparison

## Troubleshooting

### Common Issues

**Images not displaying:**
- Check image URLs are accessible
- Verify CORS settings for external images
- Ensure proper image formats (JPG, PNG, WebP)

**Touch gestures not working:**
- Verify useSwipe hook is properly imported
- Check for conflicting touch event handlers
- Test on actual mobile devices, not just browser dev tools

**Performance issues:**
- Optimize image sizes and formats
- Consider implementing virtual scrolling for large galleries
- Use appropriate thumbnail sizes

**Accessibility concerns:**
- Always provide meaningful alt text
- Test with screen readers
- Ensure proper keyboard navigation