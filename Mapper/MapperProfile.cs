using AutoMapper;
using PaperMillsInventory.Models.Entity.Account;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.Entity.Customer;
using PaperMillsInventory.Models.Entity.Department;
using PaperMillsInventory.Models.Entity.Product;
using PaperMillsInventory.Models.Entity.Purchase;
using PaperMillsInventory.Models.Entity.Reports;
using PaperMillsInventory.Models.Entity.Stock;
using PaperMillsInventory.Models.Entity.Supplier;
using PaperMillsInventory.Models.Entity.TransactionType;
using PaperMillsInventory.Models.Entity.Units;
using PaperMillsInventory.Models.ViewModels.Account;
using PaperMillsInventory.Models.ViewModels.Category;
using PaperMillsInventory.Models.ViewModels.Customer;
using PaperMillsInventory.Models.ViewModels.Department;
using PaperMillsInventory.Models.ViewModels.Product;
using PaperMillsInventory.Models.ViewModels.Purchase;
using PaperMillsInventory.Models.ViewModels.Reports;
using PaperMillsInventory.Models.ViewModels.Role;
using PaperMillsInventory.Models.ViewModels.Sales;
using PaperMillsInventory.Models.ViewModels.Stock;
using PaperMillsInventory.Models.ViewModels.Supplier;
using PaperMillsInventory.Models.ViewModels.TransactionType;
using PaperMillsInventory.Models.ViewModels.Units;

namespace PaperMillsInventory.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<SignUpViewModel, SignUpEntity>().ReverseMap()
                .ForMember(dest => dest.RoleName,
                   opt => opt.MapFrom(src => src!.Role!.Role!))
                .ForMember(dest => dest.DepartmentName,
                   opt => opt.MapFrom(src => src!.Department!.DepartmentName!));
            
            CreateMap<LoginViewModel, LoginEntity>().ReverseMap();

            CreateMap<CategoryViewModel, CategoryEntity>().ReverseMap();

            CreateMap<TransactionTypeViewModel, TransactionTypeEntity>().ReverseMap();

            CreateMap<SupplierViewModel, SupplierEntity>().ReverseMap();

            CreateMap<CustomerViewModel, CustomerEntity>().ReverseMap();

            CreateMap<ProductViewModel, ProductEntity>().ReverseMap()
                .ForMember(dest => dest.CategoryName,
                opt => opt.MapFrom(src => src!.Category!.Category))
                .ForMember(dest => dest.UnitName, opt => opt.MapFrom(src => src!.Unit!.UnitCode));

            CreateMap<PurchaseHeaderViewModel, HeaderEntity>().ReverseMap()
                .ForMember(dest => dest.SupplierName,
                    opt => opt.MapFrom(src => src!.Supplier!.SupplierName))
                .ForMember(dest => dest.ContactNo,
                    opt => opt.MapFrom(src => src!.Supplier!.Contactnumber))
                .ForMember(dest => dest.TransactionName,
                    opt => opt.MapFrom(src => src!.TransactionType!.TransactionType));

            CreateMap<PurchaseDetailViewModel, DetailEntity>().ReverseMap()
                    .ForMember(dest => dest.DetailID,
                    opt => opt.MapFrom(src =>
                        src.DetailID == Guid.Empty
                            ? Guid.NewGuid()
                            : src.DetailID));

            CreateMap<SalesHeaderViewModel, HeaderEntity>().ReverseMap()
               .ForMember(dest => dest.CustomerName,
                   opt => opt.MapFrom(src => src!.Customer!.CustomerName))
               .ForMember(dest => dest.ContactNo,
                   opt => opt.MapFrom(src => src!.Customer!.Contactnumber))
               .ForMember(dest => dest.TransactionName,
                   opt => opt.MapFrom(src => src!.TransactionType!.TransactionType));

            CreateMap<SalesDetailViewModel, DetailEntity>().ReverseMap()
                .ForMember(dest => dest.DetailID,
                    opt => opt.MapFrom(src =>
                        src.DetailID == Guid.Empty ? Guid.NewGuid() : src.DetailID))
                .ForMember(dest => dest.AvilableQty,
                   opt => opt.MapFrom(src => src!.Product!.Quantity))
                .ForMember(dest => dest.UnitCode,
                   opt => opt.MapFrom(src => src!.Product!.Unit!.UnitCode));


            CreateMap<UnitViewModel, UnitsEntity>().ReverseMap();

            CreateMap<StockViewModel, StockEntity>().ReverseMap()
                .ForMember(dest => dest.ProductName,
                   opt => opt.MapFrom(src => src!.Product!.Product))
               .ForMember(dest => dest.Category,
                   opt => opt.MapFrom(src => src!.Product!.Category!.Category))
               .ForMember(dest => dest.Unit,
                   opt => opt.MapFrom(src => src!.Product!.Unit!.UnitCode))
                 .ForMember(dest => dest.IsActive,
                   opt => opt.MapFrom(src => src!.Product!.Isactive));


            CreateMap<MonthlySalesReportViewModel, MonthlySalesReport>().ReverseMap()
            .ForMember(dest => dest.ProfitPercentage,
                opt => opt.MapFrom(src =>
                    src.TotalCost == 0
                        ? 0
                        : Math.Round((src.Profit / src.TotalCost) * 100, 2)
                ));

            CreateMap<DailySalesReportViewModel, DailySalesReport>().ReverseMap()
            .ForMember(dest => dest.ProfitPercentage,
                opt => opt.MapFrom(src =>
                    src.TotalCost == 0
                        ? 0
                        : Math.Round((src.Profit / src.TotalCost) * 100, 2)
                ));

            CreateMap<ProductReportViewModel, ProductReport>().ReverseMap()
              .ForMember(dest => dest.ProfitPercentage,
                  opt => opt.MapFrom(src =>
                      src.TotalCost == 0
                          ? 0
                          : Math.Round((src.Profit / src.TotalCost) * 100, 2)
                  ));

            CreateMap<RoleEntity, RoleViewModel>().ReverseMap();

            CreateMap<DepartmentEntity, DepartmentViewModel>().ReverseMap();

        }
    }
}
