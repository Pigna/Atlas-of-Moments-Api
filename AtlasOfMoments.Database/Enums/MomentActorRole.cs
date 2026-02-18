using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum MomentActorRole
{
    [EnumMember]
    Participant,

    [EnumMember]
    Organizer,

    [EnumMember]
    Host,

    [EnumMember]
    Guest
}
