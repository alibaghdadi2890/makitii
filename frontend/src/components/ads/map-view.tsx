'use client';

import { useState, useEffect } from 'react';
import { Card, CardContent } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { getThumbnailUrl } from '@/utils/image';
import type { AdSummary } from '@/types';

interface MapViewProps {
  ads: AdSummary[];
  onLocationChange?: (bounds: { north: number; south: number; east: number; west: number }) => void;
  onAdSelect?: (ad: AdSummary) => void;
}

export function MapView({ ads, onLocationChange, onAdSelect }: MapViewProps) {
  const [selectedAd, setSelectedAd] = useState<AdSummary | null>(null);
  const [mapCenter, setMapCenter] = useState({ lat: 40.7128, lng: -74.0060 }); // Default to NYC
  const [isMapLoaded, setIsMapLoaded] = useState(false);

  // Mock map functionality - in real implementation, you'd use Google Maps, Mapbox, etc.
  useEffect(() => {
    // Simulate map loading
    const timer = setTimeout(() => {
      setIsMapLoaded(true);
    }, 1000);

    return () => clearTimeout(timer);
  }, []);

  // Group ads by approximate location for clustering
  const clusterAds = (ads: AdSummary[]) => {
    const clusters = new Map<string, AdSummary[]>();
    
    ads.forEach(ad => {
      if (ad.location) {
        // Simple clustering by city name
        const key = ad.location.toLowerCase();
        if (!clusters.has(key)) {
          clusters.set(key, []);
        }
        clusters.get(key)!.push(ad);
      }
    });
    
    return Array.from(clusters.entries()).map(([location, ads]) => ({
      location,
      ads,
      count: ads.length,
      // Mock coordinates - in real implementation, you'd geocode the location
      lat: 40.7128 + (Math.random() - 0.5) * 0.1,
      lng: -74.0060 + (Math.random() - 0.5) * 0.1,
    }));
  };

  const clusters = clusterAds(ads);

  const handleClusterClick = (cluster: { ads: AdCardData[] }) => {
    if (cluster.ads.length === 1) {
      setSelectedAd(cluster.ads[0]);
      onAdSelect?.(cluster.ads[0]);
    } else {
      // Show cluster popup or zoom in
      setSelectedAd(null);
    }
  };

  const formatPrice = (price?: number) => {
    if (!price) return 'Price not listed';
    return `$${price.toLocaleString()}`;
  };

  if (!isMapLoaded) {
    return (
      <Card className="h-96">
        <CardContent className="p-6 flex items-center justify-center h-full">
          <div className="text-center">
            <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mx-auto mb-2"></div>
            <p className="text-gray-600">Loading map...</p>
          </div>
        </CardContent>
      </Card>
    );
  }

  return (
    <Card className="h-96 relative overflow-hidden">
      {/* Mock Map Background */}
      <div className="absolute inset-0 bg-gradient-to-br from-blue-50 to-green-50">
        <div className="relative w-full h-full">
          {/* Grid pattern to simulate map */}
          <div className="absolute inset-0 opacity-20">
            <svg width="100%" height="100%">
              <defs>
                <pattern id="grid" width="40" height="40" patternUnits="userSpaceOnUse">
                  <path d="M 40 0 L 0 0 0 40" fill="none" stroke="#d1d5db" strokeWidth="1"/>
                </pattern>
              </defs>
              <rect width="100%" height="100%" fill="url(#grid)" />
            </svg>
          </div>
          
          {/* Mock roads */}
          <svg className="absolute inset-0 w-full h-full">
            <path d="M0,200 Q200,150 400,200 T800,250" stroke="#94a3b8" strokeWidth="3" fill="none" />
            <path d="M200,0 Q250,200 300,400" stroke="#94a3b8" strokeWidth="2" fill="none" />
            <path d="M0,100 L800,120" stroke="#94a3b8" strokeWidth="2" fill="none" />
          </svg>

          {/* Ad Markers/Clusters */}
          {clusters.map((cluster, index) => (
            <div
              key={`${cluster.location}-${index}`}
              className="absolute transform -translate-x-1/2 -translate-y-1/2 cursor-pointer z-10"
              style={{
                left: `${20 + (index % 5) * 15}%`,
                top: `${20 + Math.floor(index / 5) * 20}%`,
              }}
              onClick={() => handleClusterClick(cluster)}
            >
              {cluster.count === 1 ? (
                /* Single ad marker */
                <div className="relative">
                  <div className="w-8 h-8 bg-blue-600 rounded-full border-2 border-white shadow-lg flex items-center justify-center hover:bg-blue-700 transition-colors">
                    <svg className="w-4 h-4 text-white" fill="currentColor" viewBox="0 0 20 20">
                      <path fillRule="evenodd" d="M5.05 4.05a7 7 0 119.9 9.9L10 18.9l-4.95-4.95a7 7 0 010-9.9zM10 11a2 2 0 100-4 2 2 0 000 4z" clipRule="evenodd" />
                    </svg>
                  </div>
                  {selectedAd?.id === cluster.ads[0].id && (
                    <div className="absolute bottom-10 left-1/2 transform -translate-x-1/2 w-64 bg-white rounded-lg shadow-lg border p-3 z-20">
                      <div className="flex space-x-3">
                        {cluster.ads[0].images && cluster.ads[0].images.length > 0 && (
                          <img
                            src={getThumbnailUrl(cluster.ads[0].images[0].imageUrl, cluster.ads[0].images[0].thumbnailUrl) || ''}
                            alt={cluster.ads[0].title}
                            className="w-16 h-16 object-cover rounded"
                          />
                        )}
                        <div className="flex-1 min-w-0">
                          <h4 className="text-sm font-medium text-gray-900 truncate">
                            {cluster.ads[0].title}
                          </h4>
                          <p className="text-sm text-blue-600 font-medium">
                            {formatPrice(cluster.ads[0].price)}
                          </p>
                          <p className="text-xs text-gray-500">
                            {cluster.ads[0].location}
                          </p>
                        </div>
                      </div>
                    </div>
                  )}
                </div>
              ) : (
                /* Cluster marker */
                <div className="relative">
                  <div className="w-10 h-10 bg-red-600 rounded-full border-2 border-white shadow-lg flex items-center justify-center hover:bg-red-700 transition-colors">
                    <span className="text-white text-xs font-bold">{cluster.count}</span>
                  </div>
                </div>
              )}
            </div>
          ))}
        </div>
      </div>

      {/* Map Controls */}
      <div className="absolute top-4 right-4 z-20 space-y-2">
        <Button
          variant="outline"
          size="sm"
          className="bg-white shadow-md"
          onClick={() => {
            // Mock zoom in
            console.log('Zoom in');
          }}
        >
          <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
        </Button>
        <Button
          variant="outline"
          size="sm"
          className="bg-white shadow-md"
          onClick={() => {
            // Mock zoom out
            console.log('Zoom out');
          }}
        >
          <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M18 12H6" />
          </svg>
        </Button>
      </div>

      {/* Map Legend */}
      <div className="absolute bottom-4 left-4 bg-white rounded-lg shadow-md p-3 z-20">
        <div className="text-xs text-gray-600 space-y-1">
          <div className="flex items-center space-x-2">
            <div className="w-3 h-3 bg-blue-600 rounded-full"></div>
            <span>Single ad</span>
          </div>
          <div className="flex items-center space-x-2">
            <div className="w-3 h-3 bg-red-600 rounded-full"></div>
            <span>Multiple ads</span>
          </div>
        </div>
      </div>

      {/* Search This Area Button */}
      <div className="absolute top-4 left-1/2 transform -translate-x-1/2 z-20">
        <Button
          className="bg-white text-gray-700 border border-gray-300 hover:bg-gray-50 shadow-md"
          onClick={() => {
            // Mock search in current area
            onLocationChange?.({
              north: mapCenter.lat + 0.1,
              south: mapCenter.lat - 0.1,
              east: mapCenter.lng + 0.1,
              west: mapCenter.lng - 0.1,
            });
          }}
        >
          Search this area
        </Button>
      </div>

      {/* No results message */}
      {ads.length === 0 && (
        <div className="absolute inset-0 flex items-center justify-center bg-white bg-opacity-75 z-30">
          <div className="text-center">
            <svg className="mx-auto h-12 w-12 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
            </svg>
            <p className="text-gray-600">No ads found in this area</p>
            <p className="text-sm text-gray-500 mt-1">Try zooming out or adjusting your search filters</p>
          </div>
        </div>
      )}
    </Card>
  );
}