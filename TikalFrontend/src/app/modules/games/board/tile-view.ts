import { Group, Mesh } from 'three';
import { LineSegments2 } from 'three/addons/lines/LineSegments2.js';
import { Colour } from '../../../core/models/colour';
import { Tile, TravelCost } from '../models/tile';
import { TroopAssignment, TroopType } from '../models/troop-assignment';
import { Hoverable } from './utils/board-hover';
import { BoardResources, TILE_HEIGHT } from './board-resources';
import { EDGE_OFFSETS, hexToWorld } from './hex-layout';
import { troopPlaces } from './troop-layout';

const TILE_COLOURS: Record<Tile['type'], string> = {
  empty: '#3f7a4f',
  treasure: '#d9a514',
  volcano: '#7a3b2a',
  temple: '#b9b1a0',
};

// a tile previewed on a place it can not be set on
const INVALID_COLOUR = '#c0392b';

// the pieces of a player stand in this order, leaders first
const TROOP_ORDER: Record<TroopType, number> = { Leader: 0, Worker: 1 };

export class TileView implements Hoverable {
  readonly object = new Group();

  readonly body: Mesh;

  private readonly costBars = new Group();

  private readonly troops = new Group();

  private colour: string;

  private highlighted = false;

  private invalid = false;

  constructor(
    tile: Tile,
    private readonly resources: BoardResources,
    private readonly playerColours: ReadonlyMap<string, Colour> = new Map(),
  ) {
    this.colour = TILE_COLOURS[tile.type];
    this.body = new Mesh(resources.tileGeometry, resources.tileMaterials(this.colour));
    const outline = new LineSegments2(resources.tileOutlineGeometry, resources.outlineMaterial);

    this.object.add(this.body, outline, this.costBars, this.troops);
    this.update(tile);
  }

  update(tile: Tile): void {
    const { x, z } = hexToWorld(tile.coordinate);

    this.object.position.set(x, 0, z);
    this.colour = TILE_COLOURS[tile.type];
    this.applyMaterials();
    this.showCosts(tile.costs);
    this.showTroops(tile.costs, tile.troopAssignments);
  }

  setHighlighted(highlighted: boolean): void {
    this.highlighted = highlighted;
    this.applyMaterials();
  }

  setInvalid(invalid: boolean): void {
    this.invalid = invalid;
    this.applyMaterials();
  }

  private applyMaterials(): void {
    const colour = this.invalid ? INVALID_COLOUR : this.colour;
    this.body.material = this.resources.tileMaterials(colour, this.highlighted);
  }

  // one bar per cost point at each edge, an edge with a cost of 0 stays empty
  private showCosts(costs: TravelCost): void {
    this.costBars.clear();

    for (const [edge, cost] of Object.entries(costs) as [keyof TravelCost, number][]) {
      const costBars = this.resources.costBars(cost);

      if (!costBars) {
        continue;
      }

      // the bars are made for the edge facing +z, turned towards the neighbour across this edge
      const { x, z } = hexToWorld(EDGE_OFFSETS[edge]);
      const bars = new Mesh(costBars.geometry, costBars.material);
      bars.rotation.y = Math.atan2(x, z);

      this.costBars.add(bars);
    }
  }

  // the pieces stand along the border, the pieces of a player next to each other, the middle stays free
  private showTroops(costs: TravelCost, assignments: readonly TroopAssignment[]): void {
    this.troops.clear();

    const piecesByPlayer = new Map<string, TroopType[]>();

    for (const { userId, troopType, count } of assignments) {
      if (!this.playerColours.has(userId) || count <= 0) {
        continue;
      }

      const pieces = piecesByPlayer.get(userId) ?? [];
      pieces.push(...new Array<TroopType>(count).fill(troopType));
      piecesByPlayer.set(userId, pieces);
    }

    const places = troopPlaces(costs);
    const pieceCount = [...piecesByPlayer.values()].reduce((sum, pieces) => sum + pieces.length, 0);

    // an empty place after each player, when there is room for it
    const gap = pieceCount + piecesByPlayer.size <= places.length ? 1 : 0;

    // all places off the cost bars, and only as many on them as are missing, the first ones on the ring
    const needed = pieceCount + gap * piecesByPlayer.size;
    let missing = needed - places.filter((place) => !place.coversCosts).length;
    const usable = places.filter((place) => !place.coversCosts || missing-- > 0);

    let next = 0;

    for (const [userId, pieces] of piecesByPlayer) {
      const colour = this.playerColours.get(userId)!;
      const ordered = [...pieces].sort((a, b) => TROOP_ORDER[a] - TROOP_ORDER[b]);

      for (const type of ordered) {
        // more pieces than places: the rest share places, which only happens with a lot of troops
        const place = usable[next % usable.length];
        const piece = this.createPiece(type, colour);
        piece.position.set(place.x, TILE_HEIGHT, place.z);
        this.troops.add(piece);
        next++;
      }

      next += gap;
    }
  }

  private createPiece(type: TroopType, colour: Colour): Group {
    const piece = new Group();
    const geometry =
      type === 'Worker' ? this.resources.workerGeometry : this.resources.leaderGeometry;
    const outlineGeometry =
      type === 'Worker'
        ? this.resources.workerOutlineGeometry
        : this.resources.leaderOutlineGeometry;

    piece.add(
      new Mesh(geometry, this.resources.pieceMaterial(colour)),
      new LineSegments2(outlineGeometry, this.resources.outlineMaterial),
    );

    return piece;
  }
}
