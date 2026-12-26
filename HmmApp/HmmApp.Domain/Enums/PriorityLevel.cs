using NpgsqlTypes;

namespace HmmApp.Domain.Enums;

public enum PriorityLevel
{
    Low,
    Medium,
    High,

    [PgName("very high")]
    VeryHigh,

    [PgName("very low")]
    VeryLow
}
