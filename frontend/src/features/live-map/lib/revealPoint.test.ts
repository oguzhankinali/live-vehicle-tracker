import type { MapLayerMouseEvent } from 'react-map-gl/maplibre';
import { expect, test, vi } from 'vitest';
import { revealPoint } from './revealPoint';

function click(width: number, height: number, x: number, y: number) {
  const easeTo = vi.fn();
  const target = { getContainer: () => ({ clientWidth: width, clientHeight: height }), easeTo };
  revealPoint({ target, point: { x, y }, lngLat: [10, 60] } as unknown as MapLayerMouseEvent);

  return easeTo;
}

test('on a phone a vehicle in the lower half moves up', () => {
  const easeTo = click(375, 760, 60, 700);

  expect(easeTo).toHaveBeenCalledWith({ center: [10, 60], offset: [0, expect.closeTo(-209)] });
});

test('on a wide screen a vehicle below the side panel moves left', () => {
  expect(click(1280, 750, 1200, 300)).toHaveBeenCalledWith({ center: [10, 60], offset: [-192, 0] });
});

test('the camera stays when the vehicle remains visible', () => {
  expect(click(375, 760, 60, 200)).not.toHaveBeenCalled();
  expect(click(1280, 750, 400, 700)).not.toHaveBeenCalled();
});
