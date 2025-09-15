using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace ExpenseTracker.Api.Extension
{
    public class Mapper : Profile
    {
        //CreateMap<Expense, ExpenseDto>().ReverseMap();
        //CreateMap<CreateExpenseRequestDto, Expense>(Created, model).ReverseMap().
        //CreateMap<UpdateExpenseRequestDto, Expense>(UpdateAdapter, model).ReverseMap();
    }
}
