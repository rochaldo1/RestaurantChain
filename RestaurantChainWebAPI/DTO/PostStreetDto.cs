using System.Runtime.Serialization;

namespace RestaurantChain.WebAPI.DTO
{
    /// <summary>
    /// Улица.
    /// </summary>
    [DataContract]
    public class PostStreetDto
    {
        /// <summary>
        /// Название улицы.
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }
    }
}
