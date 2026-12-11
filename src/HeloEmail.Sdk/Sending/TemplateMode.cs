using System.Text.Json.Serialization;

namespace HeloEmail.Sdk.Sending
{
    /// <summary>
    /// How the template's subject, `html` and `text` are rendered. `liquid` — full Liquid: tags, filters and control flow. Unknown variables render empty, and content that doesn't parse is rejected with `templating_error`. `simple` — plain substitution: `{{ key }}` (optionally padded with spaces) is replaced with the value of `key` from `data`, matched case-sensitively. Anything else is left exactly as written, including unknown keys, filters, `{% %}` tags, triple braces and stray braces, so content never fails to render. Values are inserted as they are, without HTML escaping, and are not scanned again. `data` values must be strings, numbers, booleans or null (null inserts nothing). `none` — no templating: content is sent as written. Helo's own tags, such as `{{{ helo:unsubscribe }}}`, work in every mode.
    /// </summary>
    [JsonConverter(typeof(ApiEnumConverter<TemplateMode>))]
    public enum TemplateMode
    {
        Liquid,
        Simple,
        None,

        /// <summary>
        /// A value this version of the SDK doesn't know, which the API added after it was released.
        /// It can't be sent; upgrade the SDK to use the new value.
        /// </summary>
        // Last, so the members above keep their numbers and an unset property its default.
        [UnknownEnumValue]
        Unknown,
    }
}
