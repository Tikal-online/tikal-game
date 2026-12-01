import { Game } from '../../models/game';
import { TravelCost } from '../../models/tile';

const COSTS: TravelCost = {
  north: 1,
  northEast: 2,
  southEast: 0,
  south: 1,
  southWest: 3,
  northWest: 2,
};

export const GAME_TESTCASES: Game[] = [
  {
    id: 1,
    players: [
      {
        userId: 'u1',
        name: 'Alice',
        colour: 'Red',
        points: 10,
        isMe: false,
        turnPosition: 0,
      },
    ],
    tiles: [
      {
        type: 'empty',
        costs: COSTS,
        coordinate: { q: 0, r: 0 },
        troopAssignments: [
          { troopType: 'Leader', count: 1, userId: 'u1' },
          { troopType: 'Worker', count: 3, userId: 'u1' },
        ],
      },
      { type: 'treasure', costs: COSTS, coordinate: { q: 1, r: 0 }, troopAssignments: [] },
      {
        type: 'volcano',
        costs: COSTS,
        coordinate: { q: 0, r: 1 },
        troopAssignments: [{ troopType: 'Worker', count: 1, userId: 'u1' }],
      },
      {
        type: 'temple',
        costs: COSTS,
        coordinate: { q: -1, r: 1 },
        templeLevel: 3,
        troopAssignments: [],
      },
    ],
    currentTurnPosition: 0,
    turnPhase: 'PlaceTile',
  },
  {
    id: 2,
    players: [
      {
        userId: 'u2',
        name: 'Bob',
        colour: 'Green',
        points: 50,
        isMe: false,
        turnPosition: 0,
      },
      {
        userId: 'u3',
        name: 'Charlie',
        colour: 'Red',
        points: 50,
        isMe: true,
        turnPosition: 1,
      },
    ],
    tiles: [],
    currentTurnPosition: 1,
    turnPhase: 'Actions',
  },
  {
    id: 3,
    players: [
      {
        userId: 'u4',
        name: 'Dana',
        colour: 'Blue',
        points: 5,
        isMe: false,
        turnPosition: 0,
      },
      {
        userId: 'u5',
        name: 'Eve',
        colour: 'Yellow',
        points: 8,
        isMe: true,
        turnPosition: 2,
      },
    ],
    tiles: [],
    currentTurnPosition: 2,
    turnPhase: 'PlaceTile',
  },
  {
    id: 4,
    players: [
      {
        userId: 'u6',
        name: 'Frank',
        colour: 'Black',
        points: 3,
        isMe: true,
        turnPosition: 0,
      },
      {
        userId: 'u7',
        name: 'Grace',
        colour: 'Green',
        points: 6,
        isMe: false,
        turnPosition: 1,
      },
    ],
    tiles: [],
    currentTurnPosition: 1,
    turnPhase: 'Actions',
  },
  {
    id: 5,
    players: [
      {
        userId: 'u8',
        name: 'Heidi',
        colour: 'Red',
        points: 0,
        isMe: false,
        turnPosition: 0,
      },
      {
        userId: 'u9',
        name: 'Ivan',
        colour: 'Blue',
        points: 0,
        isMe: true,
        turnPosition: 1,
      },
      {
        userId: 'u10',
        name: 'Judy',
        colour: 'Yellow',
        points: 0,
        isMe: false,
        turnPosition: 2,
      },
    ],
    tiles: [],
    currentTurnPosition: 0,
    turnPhase: 'PlaceTile',
  },
  {
    id: 6,
    players: [
      {
        userId: 'u11',
        name: 'Ken',
        colour: 'Green',
        points: 14,
        isMe: false,
        turnPosition: 0,
      },
      {
        userId: 'u12',
        name: 'Liam',
        colour: 'Black',
        points: 9,
        isMe: true,
        turnPosition: 1,
      },
      {
        userId: 'u13',
        name: 'Mia',
        colour: 'Red',
        points: 11,
        isMe: false,
        turnPosition: 3,
      },
    ],
    tiles: [],
    currentTurnPosition: 1,
    turnPhase: 'PlaceTile',
  },
];

export const DEFAULT_TEST_GAME = GAME_TESTCASES[0];
