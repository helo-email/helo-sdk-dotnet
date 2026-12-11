namespace HeloEmail.Sdk.Sending
{
    public class SendBroadcastResponse
    {
        /// <summary>
        /// `accepted` — broadcast queued successfully. `delayed` — transient submission error, will be retried automatically. A broadcast that can't be sent is refused with a 422, whose `code` says why.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Unique identifier for the broadcast. Use this to track progress via `GET /broadcasts/{id}`.
        /// </summary>
        public string BroadcastId { get; set; }
    }
}
