using SBERP.Security.Enum;

namespace SBERP.Security.Models.Response
{
    /// <summary>
    /// This is the important class for passing the response into front-end.
    /// </summary>
    public class DataResponse
    {
        public bool Success { get; set; }
        /// <summary>Text in the request language (English or Arabic), filled from <see cref="MessageCode"/>.</summary>
        public string? Message { get; set; }
        /// <summary>
        /// Stable, untranslated code of <see cref="Message"/> (the ConstantSupplier constant name, e.g.
        /// AUTH_INVALID_CREDENTIAL_MSG). Clients may map it to their own text; set by
        /// <see cref="SBERP.Security.Filter.LocalizeResponseFilter"/> when a service only set Message.
        /// </summary>
        public string? MessageCode { get; set; }
        /// <summary>Values for the {0}… placeholders of the code's text (never serialized).</summary>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public object?[]? MessageArgs { get; set; }
        public EnumResponseType MessageType { get; set; }
        public int ResponseCode { get; set; }
        public object? Result { get; set; }
    }
}
