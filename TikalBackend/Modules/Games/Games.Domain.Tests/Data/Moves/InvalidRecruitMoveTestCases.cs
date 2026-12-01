using Games.Domain.Entities;
using Games.Domain.Entities.Moves;
using Games.Domain.Enums;
using Games.Domain.Types;
using Shared.Domain.Enums;

namespace Games.Domain.Tests.Data.Moves;

public class InvalidRecruitMoves : TheoryData<Game, RecruitMove>
{
    public InvalidRecruitMoves()
    {
        // a leader on (1, 0), a placed tile right next to the recruit field
        Add(
            new Game
            {
                LobbyId = 1,
                TurnPhase = TurnPhase.Actions,
                CurrentTurnPosition = 0,
                RemainingActionPoints = 10,
                Players =
                [
                    new Player
                    {
                        UserId = "ebb73b46-d8fd-460e-ae24-848d8c20141f",
                        Name = "Player1",
                        Colour = Colour.Red,
                        Points = 0,
                        TurnPosition = 0
                    },
                    new Player
                    {
                        UserId = "1a6a2a19-d2a3-46eb-b732-da1550ccc8d1",
                        Name = "Player2",
                        Colour = Colour.Black,
                        Points = 0,
                        TurnPosition = 1
                    }
                ],
                Tiles =
                [
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(0, 0)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(North: 1, NorthEast: 1, South: 1),
                        Coordinate = new HexCoordinate(0, -1)
                    },
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(1, -1)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(NorthEast: 1, NorthWest: 1),
                        Coordinate = new HexCoordinate(1, 0)
                    }
                ]
            },
            new RecruitMove
            {
                Coordinate = new HexCoordinate(1, 0),
                TroopType = TroopType.Leader
            }
        );
        // a worker on (0, -1), a placed temple tile that is not the recruit field
        Add(
            new Game
            {
                LobbyId = 2,
                TurnPhase = TurnPhase.Actions,
                CurrentTurnPosition = 1,
                RemainingActionPoints = 10,
                Players =
                [
                    new Player
                    {
                        UserId = "ebb73b46-d8fd-460e-ae24-848d8c20141f",
                        Name = "Player1",
                        Colour = Colour.Red,
                        Points = 0,
                        TurnPosition = 0
                    },
                    new Player
                    {
                        UserId = "1a6a2a19-d2a3-46eb-b732-da1550ccc8d1",
                        Name = "Player2",
                        Colour = Colour.Black,
                        Points = 0,
                        TurnPosition = 1
                    }
                ],
                Tiles =
                [
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(0, 0)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(North: 1, NorthEast: 1, South: 1),
                        Coordinate = new HexCoordinate(0, -1)
                    },
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(1, -1)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(NorthEast: 1, NorthWest: 1),
                        Coordinate = new HexCoordinate(1, 0)
                    }
                ]
            },
            new RecruitMove
            {
                Coordinate = new HexCoordinate(0, -1),
                TroopType = TroopType.Worker
            }
        );
        // a leader on (-1, 1), a free place next to the recruit field
        Add(
            new Game
            {
                LobbyId = 3,
                TurnPhase = TurnPhase.Actions,
                CurrentTurnPosition = 2,
                RemainingActionPoints = 10,
                Players =
                [
                    new Player
                    {
                        UserId = "ebb73b46-d8fd-460e-ae24-848d8c20141f",
                        Name = "Player1",
                        Colour = Colour.Red,
                        Points = 0,
                        TurnPosition = 0
                    },
                    new Player
                    {
                        UserId = "1a6a2a19-d2a3-46eb-b732-da1550ccc8d1",
                        Name = "Player2",
                        Colour = Colour.Black,
                        Points = 0,
                        TurnPosition = 1
                    },
                    new Player
                    {
                        UserId = "5d0c1f5e-7c0b-4f0a-9a57-1c4c6b0f2f11",
                        Name = "Player3",
                        Colour = Colour.Green,
                        Points = 0,
                        TurnPosition = 2
                    }
                ],
                Tiles =
                [
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(0, 0)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(North: 1, NorthEast: 1, South: 1),
                        Coordinate = new HexCoordinate(0, -1)
                    },
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(1, -1)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(NorthEast: 1, NorthWest: 1),
                        Coordinate = new HexCoordinate(1, 0)
                    },
                    new TreasureTile
                    {
                        Costs = new TravelCosts(South: 2, SouthWest: 1),
                        Coordinate = new HexCoordinate(1, -2)
                    },
                    new VolcanoTile
                    {
                        Costs = new TravelCosts(),
                        Coordinate = new HexCoordinate(2, -1)
                    }
                ]
            },
            new RecruitMove
            {
                Coordinate = new HexCoordinate(-1, 1),
                TroopType = TroopType.Leader
            }
        );
        // a worker on (2, -1), a volcano far from the recruit field
        Add(
            new Game
            {
                LobbyId = 4,
                TurnPhase = TurnPhase.Actions,
                CurrentTurnPosition = 3,
                RemainingActionPoints = 10,
                Players =
                [
                    new Player
                    {
                        UserId = "ebb73b46-d8fd-460e-ae24-848d8c20141f",
                        Name = "Player1",
                        Colour = Colour.Red,
                        Points = 0,
                        TurnPosition = 0
                    },
                    new Player
                    {
                        UserId = "1a6a2a19-d2a3-46eb-b732-da1550ccc8d1",
                        Name = "Player2",
                        Colour = Colour.Black,
                        Points = 0,
                        TurnPosition = 1
                    },
                    new Player
                    {
                        UserId = "5d0c1f5e-7c0b-4f0a-9a57-1c4c6b0f2f11",
                        Name = "Player3",
                        Colour = Colour.Green,
                        Points = 0,
                        TurnPosition = 2
                    },
                    new Player
                    {
                        UserId = "b0a4c1de-3c52-4f7b-8a0e-0d7f3f6a9c22",
                        Name = "Player4",
                        Colour = Colour.Blue,
                        Points = 0,
                        TurnPosition = 3
                    }
                ],
                Tiles =
                [
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(0, 0)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(North: 1, NorthEast: 1, South: 1),
                        Coordinate = new HexCoordinate(0, -1)
                    },
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(1, -1)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(NorthEast: 1, NorthWest: 1),
                        Coordinate = new HexCoordinate(1, 0)
                    },
                    new TreasureTile
                    {
                        Costs = new TravelCosts(South: 2, SouthWest: 1),
                        Coordinate = new HexCoordinate(1, -2)
                    },
                    new VolcanoTile
                    {
                        Costs = new TravelCosts(),
                        Coordinate = new HexCoordinate(2, -1)
                    }
                ]
            },
            new RecruitMove
            {
                Coordinate = new HexCoordinate(2, -1),
                TroopType = TroopType.Worker
            }
        );
        // a leader on (5, -4), a place without any tile
        Add(
            new Game
            {
                LobbyId = 5,
                TurnPhase = TurnPhase.Actions,
                CurrentTurnPosition = 0,
                RemainingActionPoints = 10,
                Players =
                [
                    new Player
                    {
                        UserId = "ebb73b46-d8fd-460e-ae24-848d8c20141f",
                        Name = "Player1",
                        Colour = Colour.Red,
                        Points = 0,
                        TurnPosition = 0
                    },
                    new Player
                    {
                        UserId = "1a6a2a19-d2a3-46eb-b732-da1550ccc8d1",
                        Name = "Player2",
                        Colour = Colour.Black,
                        Points = 0,
                        TurnPosition = 1
                    }
                ],
                Tiles =
                [
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(0, 0)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(North: 1, NorthEast: 1, South: 1),
                        Coordinate = new HexCoordinate(0, -1)
                    },
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(1, -1)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(NorthEast: 1, NorthWest: 1),
                        Coordinate = new HexCoordinate(1, 0)
                    }
                ]
            },
            new RecruitMove
            {
                Coordinate = new HexCoordinate(5, -4),
                TroopType = TroopType.Leader
            }
        );
        // a worker on the recruit field (0, 0), which would be valid, but the turn has no action points left
        Add(
            new Game
            {
                LobbyId = 6,
                TurnPhase = TurnPhase.Actions,
                CurrentTurnPosition = 0,
                RemainingActionPoints = 0,
                Players =
                [
                    new Player
                    {
                        UserId = "ebb73b46-d8fd-460e-ae24-848d8c20141f",
                        Name = "Player1",
                        Colour = Colour.Red,
                        Points = 0,
                        TurnPosition = 0
                    },
                    new Player
                    {
                        UserId = "1a6a2a19-d2a3-46eb-b732-da1550ccc8d1",
                        Name = "Player2",
                        Colour = Colour.Black,
                        Points = 0,
                        TurnPosition = 1
                    }
                ],
                Tiles =
                [
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(0, 0)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(North: 1, NorthEast: 1, South: 1),
                        Coordinate = new HexCoordinate(0, -1)
                    },
                    new EmptyTile
                    {
                        Costs = new TravelCosts(North: 1, NorthEast: 1, SouthEast: 1),
                        Coordinate = new HexCoordinate(1, -1)
                    },
                    new TempleTile
                    {
                        TempleLevel = 1,
                        Costs = new TravelCosts(NorthEast: 1, NorthWest: 1),
                        Coordinate = new HexCoordinate(1, 0)
                    }
                ]
            },
            new RecruitMove
            {
                Coordinate = new HexCoordinate(0, 0),
                TroopType = TroopType.Worker
            }
        );
    }
}