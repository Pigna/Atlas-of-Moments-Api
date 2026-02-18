using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum MomentCategory
{
    [EnumMember]
    PersonalActivities,

    [EnumMember]
    SocialMoments,

    [EnumMember]
    LifeMilestones,

    [EnumMember]
    LocationBased,

    [EnumMember]
    PublicMoments,

    [EnumMember]
    CollaborativeMoments
}
