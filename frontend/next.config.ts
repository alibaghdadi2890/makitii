import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  images: {
    remotePatterns: [
      // Local development - User API
      {
        protocol: 'http',
        hostname: 'localhost',
        port: '5018',
        pathname: '/uploads/**',
      },
      {
        protocol: 'https',
        hostname: 'localhost',
        port: '5018',
        pathname: '/uploads/**',
      },
      // Local development - Admin API (if needed)
      {
        protocol: 'http',
        hostname: 'localhost',
        port: '5267',
        pathname: '/uploads/**',
      },
      // Add your production domain here when deploying
      // {
      //   protocol: 'https',
      //   hostname: 'your-domain.com',
      //   pathname: '/uploads/**',
      // },
    ],
  },
};

export default nextConfig;
