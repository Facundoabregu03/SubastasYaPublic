using Application.DTOs.Wallet;
using Application.DTOs.Category;
using Application.DTOs.Bid;
using Application.DTOs.Auction;
using Application.DTOs.User;
using AutoMapper;
using Domain.Entities;
using Application.Services;
using Application.DTOs.Notification;
namespace Application.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {

            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserMeDto>().ReverseMap();
            CreateMap<Auction, AuctionDto>()
                .ForMember(c => c.Category, c => c.MapFrom(cat => cat.Category.Name));
            CreateMap<Auction, AuctionCardFilterModel>()
                .ForMember(d => d.CategoryName, s => s.MapFrom(s => s.Category.Name))
                .ForMember(s=>s.ImageUrl, d=>d.MapFrom(src=>src.ImageUrl))
                .ForMember(s => s.CurrentBid, d => d.MapFrom(src => src.CurrentPrice));
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Wallet, WalletDto>().ReverseMap();
            CreateMap<TransactionLedger, TransactionLedgerDto>().ReverseMap();
            CreateMap<Bid, BidDto>().ForMember(d => d.Username, d => d.MapFrom(o => FormatService.Anonimizar(o.Buyer.Username)));
            CreateMap<Notification, NotificationDto>().ReverseMap();
        }
    }
}
