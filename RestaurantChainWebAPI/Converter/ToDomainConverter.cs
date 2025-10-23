using RestaurantChain.WebAPI.DTO;

namespace RestaurantChain.WebAPI.Converter
{
    public static class ToDomainConverter
    {
        public static Domain.Models.Streets ToDomain(this StreetDto model)
        {
            return new Domain.Models.Streets 
            {
                Id = model.Id,
                StreetName = model.Name,
            };
        }

        public static Domain.Models.Streets ToDomain(this PostStreetDto model)
        {
            return new Domain.Models.Streets
            {
                StreetName = model.Name,
            };
        }
    }
}
