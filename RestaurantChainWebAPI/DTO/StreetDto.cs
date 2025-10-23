using System.Runtime.Serialization;

namespace RestaurantChain.WebAPI.DTO
{
    /// <summary>
    /// Улица.
    /// </summary>
    [DataContract]
    public class StreetDto
    {
        /// <summary>
        /// Идентификатор улицы.
        /// </summary>
        [DataMember(Name = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Название улицы.
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }
    }
}
