using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum MapComponentType
{
    [EnumMember]
    World = 0,

    [EnumMember]
    Continent = 1,

    [EnumMember]
    Country = 2,

    [EnumMember]
    Province = 3,

    [EnumMember]
    City = 4,

    [EnumMember]
    Neighborhood = 5,

    [EnumMember]
    Location = 6,

    [EnumMember]
    Building = 7,

    [EnumMember]
    Floor = 8,

    [EnumMember]
    Room = 9,

    [EnumMember]
    Custom = 10
}
