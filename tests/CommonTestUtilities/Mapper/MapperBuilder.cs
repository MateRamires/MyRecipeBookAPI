using AutoMapper;
using CommonTestUtilities.IdEncryption;
using MyRecipeBook.Application.Services.Automapper;

namespace CommonTestUtilities.Mapper;

public class MapperBuilder
{
    public static IMapper Build() 
    {
        var idEncripter = IdEncripterBuilder.Build();

        return new AutoMapper.MapperConfiguration(options =>
        {
            options.AddProfile(new AutoMapping(idEncripter));
        }).CreateMapper();
    }
}
