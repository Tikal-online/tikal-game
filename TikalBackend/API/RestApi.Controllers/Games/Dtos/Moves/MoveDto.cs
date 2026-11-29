using System.Text.Json.Serialization;

namespace RestApi.Controllers.Games.Dtos.Moves;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RecruitMoveDto), "recruit")]
public abstract record MoveDto
{
}