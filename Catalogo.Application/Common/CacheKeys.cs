namespace Catalogo.Application.Common
{
    internal static class CacheKeys
    {
        public static string Categoria(int? id) => $"Categoria_{id}";
        public static string Categorias() => "CacheCategorias";
    }
}
