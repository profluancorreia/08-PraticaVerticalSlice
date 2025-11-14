using Microsoft.EntityFrameworkCore;
using AprendizadoVerticalSlice.Infraestrutura;

namespace AprendizadoVerticalSlice.Funcionalidades.Categorias.ObterCategoriaPorId;

/// <summary>
/// Resposta contendo os dados de um produto
/// </summary>
public record CategoriaResposta(
    int CategoriaId,
    string NomeCategoria
);

/// <summary>
/// Handler responsável por obter um produto específico por ID
/// </summary>
public class ObterCategoriaPorIdHandler
{
    private readonly BancoDeDados _bancoDeDados;

    public ObterCategoriaPorIdHandler(BancoDeDados bancoDeDados)
    {
        _bancoDeDados = bancoDeDados;
    }

    public async Task<CategoriaResposta?> Executar(int id)
    {
        // Busca o produto com sua categoria
        var categoria = await _bancoDeDados.Categorias
            .Where(c => c.Id == id)
            .Select(c => new CategoriaResposta(
                c.Id,
                c.Nome
            ))
            .FirstOrDefaultAsync();

        return categoria;
    }
}
