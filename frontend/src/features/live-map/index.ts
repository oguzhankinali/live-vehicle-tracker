'use client';

import dynamic from 'next/dynamic';

/** MapLibre needs a browser and is large, so it is loaded separately and never on the server. */
export const LiveMap = dynamic(() => import('./components/LiveMap').then((module) => module.LiveMap), {
  ssr: false,
});
