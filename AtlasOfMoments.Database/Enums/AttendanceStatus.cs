using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum AttendanceStatus
{
    [EnumMember]
    Invited = 0,

    [EnumMember]
    Attending = 1,

    [EnumMember]
    Maybe = 2,

    [EnumMember]
    NotAttending = 3
}
