using System.Text.Json.Serialization;

namespace HeloEmail.Sdk.Channels
{
    /// <summary>
    /// Who handles unsubscribes for a channel's broadcasts.
    /// 
    /// - `helo`: Helo adds its own unsubscribe link and `List-Unsubscribe` header, and suppresses
    /// recipients who unsubscribe.
    /// - `delegated`: each broadcast message supplies its own `List-Unsubscribe` URL. Helo proxies it,
    /// forwards one-click unsubscribes to it, and suppresses the recipient itself only if that URL
    /// stops working.
    /// - `external`: the message's own `List-Unsubscribe` header is sent unchanged, and Helo handles no
    /// unsubscribes. Must be enabled for the account first.
    /// </summary>
    [JsonConverter(typeof(ApiEnumConverter<UnsubscribeMode>))]
    public enum UnsubscribeMode
    {
        Helo,
        Delegated,
        External,

        /// <summary>
        /// A value this version of the SDK doesn't know, which the API added after it was released.
        /// It can't be sent; upgrade the SDK to use the new value.
        /// </summary>
        // Last, so the members above keep their numbers and an unset property its default.
        [UnknownEnumValue]
        Unknown,
    }
}
