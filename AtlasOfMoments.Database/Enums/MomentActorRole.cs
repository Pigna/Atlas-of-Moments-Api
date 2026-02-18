using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum MomentActorRole
{
    [EnumMember]
    Participant = 0,

    [EnumMember]
    Organizer = 1,

    [EnumMember]
    Host = 2,

    [EnumMember]
    Guest = 3
}
