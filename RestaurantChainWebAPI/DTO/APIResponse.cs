using System.Runtime.Serialization;

namespace RestaurantChain.WebAPI.DTO
{
    [DataContract]
    public class APIResponse<T> : APIResponse
    {
        [DataMember(Name = "data")]
        public T Data { get; set; }

        public APIResponse(T data)
        {
            Data = data;
        }
    }

    [DataContract]
    public class APIResponse
    {
        [DataMember(Name = "success")]
        public bool Success => Code == 200;

        [DataMember(Name = "errors")]
        public string[] Errors { get; set; }

        [DataMember(Name = "code")]
        public int Code { get; set; } = 200;
    }
}
