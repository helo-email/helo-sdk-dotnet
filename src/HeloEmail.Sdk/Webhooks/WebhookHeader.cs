namespace HeloEmail.Sdk.Webhooks
{
    /// <summary>
    /// A custom HTTP header to include in webhook deliveries.
    /// </summary>
    public class WebhookHeader
    {
        /// <summary>
        /// Header name. Must start with X-Customer- (e.g. X-Customer-Id), and can't exceed 100 characters.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Header value. Can't exceed 4,000 characters.
        /// </summary>
        public string Value { get; set; }
    }
}
