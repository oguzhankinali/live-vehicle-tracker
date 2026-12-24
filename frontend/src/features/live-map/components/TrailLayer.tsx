import type { FeatureCollection } from 'geojson';
import { useEffect, useEffectEvent, useMemo } from 'react';
import { Layer, Source, useMap } from 'react-map-gl/maplibre';
import { readColorToken } from '../lib/colorTokens';
import { toLine, toPoint, type MapPosition } from '../lib/geoJson';
import { getVisibleAreaPadding } from '../lib/visibleArea';
import { VEHICLE_LAYER_ID } from './VehicleLayer';

const MAX_FIT_ZOOM = 15;
const ROUND_LINE = { 'line-join': 'round', 'line-cap': 'round' } as const;

export interface MapTrail {
  /** Changes when another trail is shown, but not when a live position extends the trail. */
  id: string;
  points: readonly MapPosition[];
}

export function TrailLayer({ trail }: { trail: MapTrail }) {
  const { current: map } = useMap();
  const { points } = trail;

  const fitTrail = useEffectEvent(() => {
    if (!map || points.length === 0) {
      return;
    }

    const longitudes = points.map((point) => point.longitude);
    const latitudes = points.map((point) => point.latitude);

    map.fitBounds(
      [
        [Math.min(...longitudes), Math.min(...latitudes)],
        [Math.max(...longitudes), Math.max(...latitudes)],
      ],
      { padding: getVisibleAreaPadding(map.getContainer()), maxZoom: MAX_FIT_ZOOM },
    );
  });

  useEffect(() => {
    fitTrail();
  }, [trail.id]);

  const line = useMemo(() => toLine(points), [points]);
  const ends = useMemo<FeatureCollection>(() => {
    const first = points[0];
    const last = points.at(-1);

    return {
      type: 'FeatureCollection',
      features: first && last ? [toPoint(first, { end: 'start' }), toPoint(last, { end: 'last' })] : [],
    };
  }, [points]);

  return (
    <>
      <Source id="trail" type="geojson" data={line}>
        <Layer
          id="trail-outline"
          type="line"
          beforeId={VEHICLE_LAYER_ID}
          layout={ROUND_LINE}
          paint={{ 'line-color': readColorToken('surface'), 'line-width': 7 }}
        />
        <Layer
          id="trail"
          type="line"
          beforeId={VEHICLE_LAYER_ID}
          layout={ROUND_LINE}
          paint={{ 'line-color': readColorToken('trail'), 'line-width': 4 }}
        />
      </Source>
      <Source id="trail-ends" type="geojson" data={ends}>
        <Layer
          id="trail-ends"
          type="circle"
          paint={{
            'circle-radius': 7,
            'circle-color': [
              'match',
              ['get', 'end'],
              'start',
              readColorToken('trail-start'),
              readColorToken('trail-end'),
            ],
            'circle-stroke-width': 2,
            'circle-stroke-color': readColorToken('surface'),
          }}
        />
      </Source>
    </>
  );
}
