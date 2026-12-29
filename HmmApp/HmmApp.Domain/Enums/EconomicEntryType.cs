using NpgsqlTypes;

namespace HmmApp.Domain.Enums;

public enum EconomicEntryType
{
    Income,
    Food,
    Technology,
    Medical,
    Tax,
    Subscription,
    GoingOut,
    Fuel,
    Mortage,
    Insurance,

    [PgName("light bill")]
    LightBill,

    [PgName("water bill")]
    WaterBill,

    [PgName("internet bill")]
    InternetBill
}
