using RestaurantChain.WebAPI.DTO;

namespace RestaurantChain.WebAPI.Converter
{
    public static class ToDtoConverter
    {
        public static StreetDto ToDto(this Domain.Models.Streets model)
        {
            return new StreetDto
            {
                Id = model.Id,
                Name = model.StreetName,
            };
        }
    }
}
