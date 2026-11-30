using RestApi.Controllers.Games.Dtos;
using RestApi.Controllers.Games.Dtos.Moves;
using RestApi.Controllers.Shared.Dtos.Enums;

namespace TikalBackend.IntegrationTests.Modules.Games.Dtos;

// moves that are valid in a freshly started game once it is in the action phase
internal class ValidMoveDtos : TheoryData<MoveDto>
{
    public ValidMoveDtos()
    {
        // recruiting on the recruit field (0, 0)
        Add(new RecruitMoveDto() { Coordinate = new HexCoordinateDto(0, 0), TroopType = TroopTypeDto.Leader });
        Add(new RecruitMoveDto() { Coordinate = new HexCoordinateDto(0, 0), TroopType = TroopTypeDto.Worker });
    }
}