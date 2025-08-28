namespace MyRecipeBook.Communication.Responses;

public class ResponseRecipesJson
{
    public IList<ResponseShortRecipeJson> Recipes { get; set; } = []; //Para o frontend eh benefico devolver uma lista, e essa lista eh uma lista de objetos com as propriedades. Fica melhor que devolver diretamente os parametros na resposta sem uma lista.
}
