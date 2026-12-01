import { TravelCost } from '../models/tile';
import { EDGE_OFFSETS, hexToWorld, WorldPosition } from './hex-layout';

// the middle of a tile stays free, the pieces stand along its border

// the corners have room for two pieces one behind the other, beside the cost bars of both edges
const CORNER_DISTANCES = [0.8, 0.6];

// next to the middle of a side two pieces stand this far from the centre, where the cost bars of the edge are
const SIDE_DISTANCE = 0.62;
const SIDE_OFFSET = 0.12;

export type TroopPlace = WorldPosition & {
  /** Whether a piece here stands on the travel cost bars of its edge. */
  coversCosts: boolean;
};

/**
 * The places along the border of a tile a piece can stand on, clockwise around the tile:
 * the two places in a corner, then the two in the middle of the next side, and so on.
 * The places in the middle of a side cover its cost bars, unless that edge costs nothing.
 */
export function troopPlaces(costs: TravelCost): TroopPlace[] {
  return Array.from({ length: 6 }, (_, k) => {
    // flat topped: corner k lies at k * 60 degrees, the side after it faces k * 60 + 30 degrees
    const cornerAngle = (k * Math.PI) / 3;
    const sideAngle = cornerAngle + Math.PI / 6;
    const coversCosts = costs[edgeFacing(sideAngle)] > 0;

    const corner = CORNER_DISTANCES.map((distance) => ({
      x: distance * Math.cos(cornerAngle),
      z: distance * Math.sin(cornerAngle),
      coversCosts: false,
    }));

    const side = [-SIDE_OFFSET, SIDE_OFFSET].map((offset) => ({
      x: SIDE_DISTANCE * Math.cos(sideAngle) - offset * Math.sin(sideAngle),
      z: SIDE_DISTANCE * Math.sin(sideAngle) + offset * Math.cos(sideAngle),
      coversCosts,
    }));

    return [...corner, ...side];
  }).flat();
}

// the edge whose outward direction is closest to the given angle on the ground plane
function edgeFacing(angle: number): keyof TravelCost {
  const alignment = (edge: keyof TravelCost): number => {
    const { x, z } = hexToWorld(EDGE_OFFSETS[edge]);

    return (x * Math.cos(angle) + z * Math.sin(angle)) / Math.hypot(x, z);
  };

  const edges = Object.keys(EDGE_OFFSETS) as (keyof TravelCost)[];

  return edges.reduce((best, edge) => (alignment(edge) > alignment(best) ? edge : best), edges[0]);
}
