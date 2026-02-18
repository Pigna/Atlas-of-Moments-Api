using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum MapComponentType
{
    [EnumMember]
    World,

    [EnumMember]
    Continent,

    [EnumMember]
    Country,

    [EnumMember]
    Province,

    [EnumMember]
    City,

    [EnumMember]
    Neighborhood,

    [EnumMember]
    Location,

    [EnumMember]
    Building,

    [EnumMember]
    Floor,

    [EnumMember]
    Room,

    [EnumMember]
    Custom
}
