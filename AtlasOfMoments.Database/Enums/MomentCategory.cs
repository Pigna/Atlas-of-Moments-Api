using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum MomentCategory
{
    [EnumMember]
    PersonalActivities = 0,

    [EnumMember]
    SocialMoments = 1,

    [EnumMember]
    LifeMilestones = 2,

    [EnumMember]
    LocationBased = 3,

    [EnumMember]
    PublicMoments = 4,

    [EnumMember]
    CollaborativeMoments = 5
}
