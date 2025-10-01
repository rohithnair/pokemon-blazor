using Kontent.Ai.Delivery.Abstractions;

namespace PokemonApp.Models
{

    public class PokemonList : IContentItem
    {
        public IContentItemSystemAttributes System { get; set; } = null!;

        // Remove JsonProperty - Kontent.ai SDK maps by property names
        public IEnumerable<Pokemon> Pokemons { get; set; } = new List<Pokemon>();
    }

    public class Pokemon : IContentItem
    {
        public IContentItemSystemAttributes System { get; set; } = null!;

        // Property names should match field codenames exactly
        public string Title { get; set; } = string.Empty; // matches "title" field
        public string Height { get; set; } = string.Empty;
        public string Weight { get; set; } = string.Empty;
        public string Abilities { get; set; } = string.Empty;

        // For assets, use IEnumerable<IAsset> - property names must match field codenames exactly
        public IEnumerable<IAsset> Main_card_image { get; set; } = new List<IAsset>();
        public IEnumerable<IAsset> Back_image { get; set; } = new List<IAsset>();
        public IEnumerable<IAsset> Front_image { get; set; } = new List<IAsset>();
    }
}