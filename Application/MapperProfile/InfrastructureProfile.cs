using AutoMapper;

public class InfrastructureProfile : Profile
{
    public InfrastructureProfile()
    {
        CreateMap<Author,AuthorGetDto>();
        CreateMap<AuthorInsertDto,Author>();
        CreateMap<AuthorUpdateDto,Author>();
        CreateMap<User,UserGetDto>();
        CreateMap<UserInsertDto,User>();
        CreateMap<UserUpdateDto,User>();
        CreateMap<Book,BookGetDto>();
        CreateMap<BookInsertDto,Book>();
        CreateMap<BookUpdateDto,Book>();
        CreateMap<BookLoan,BookLoanGetDto>();
        CreateMap<BookLoanInsertDto,BookLoan>();
        CreateMap<BookLoanUpdateDto,BookLoan>();
    }
}