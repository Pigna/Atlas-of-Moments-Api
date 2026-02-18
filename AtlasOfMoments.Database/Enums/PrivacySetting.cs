using System.Runtime.Serialization;

namespace AtlasOfMoments.Database.Enums;

[DataContract]
public enum PrivacySetting
{
    [EnumMember]
    Private,

    [EnumMember]
    Public
}
