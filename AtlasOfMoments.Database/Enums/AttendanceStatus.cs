using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum AttendanceStatus
{
    [EnumMember]
    Invited,

    [EnumMember]
    Attending,

    [EnumMember]
    Maybe,

    [EnumMember]
    NotAttending
}
