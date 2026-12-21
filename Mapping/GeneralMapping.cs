using AutoMapper;
using MYAcademy_AirBnB.Dtos.AmenityDtos;
using MYAcademy_AirBnB.Dtos.AppUserDtos;
using MYAcademy_AirBnB.Dtos.CategoryDtos;
using MYAcademy_AirBnB.Dtos.CityDtos;
using MYAcademy_AirBnB.Dtos.DistrictDtos;
using MYAcademy_AirBnB.Dtos.HouseDtos;
using MYAcademy_AirBnB.Dtos.ReviewDtos;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Entities;

namespace MYAcademy_AirBnB.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();


            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, ResultHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();
            CreateMap<GetByIdHouseDto, UpdateHouseDto>();

            CreateMap<City, CreateCityDto>().ReverseMap();
            CreateMap<City, UpdateCityDto>().ReverseMap();
            CreateMap<City, ResultCityDto>().ReverseMap();
            CreateMap<City, GetByIdCityDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();


            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();

            CreateMap<District, CreateDistrictDto>().ReverseMap();
            CreateMap<District, UpdateDistrictDto>().ReverseMap();
            CreateMap<District, ResultDistrictDto>().ReverseMap();
            CreateMap<District, GetByIdDistrictDto>().ReverseMap();

            CreateMap<Amenity, CreateAmenityDto>().ReverseMap();
            CreateMap<Amenity, UpdateAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();
            CreateMap<Amenity, GetByIdAmenityDto>().ReverseMap();

            // Doğrulama hatasında Update formunu tekrar göstermek için (view'lar GetById DTO'su bekler)
            CreateMap<UpdateCategoryDto, GetByIdCategoryDto>();
            CreateMap<UpdateDistrictDto, GetByIdDistrictDto>();
            CreateMap<UpdateAmenityDto, GetByIdAmenityDto>();
            CreateMap<UpdateHouseDto, GetByIdHouseDto>();
            CreateMap<UpdateAppUserDto, GetByIdAppUserDto>();
            CreateMap<UpdateReviewDto, GetByIdReviewDto>();
            CreateMap<UpdateCityDto, GetByIdCityDto>();

            CreateMap<Reservation, ResultReservationDto>();
            CreateMap<Reservation, GetByIdReservationDto>();
            CreateMap<GetByIdReservationDto, UpdateReservationDto>();

            CreateMap<Review, ResultReviewWithAppUsersDto>()
                .ForMember(x => x.FirstName, opt => opt.Ignore())
                .ForMember(x => x.LastName, opt => opt.Ignore());

        }
    }
}
