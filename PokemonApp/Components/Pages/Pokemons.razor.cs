using Kontent.Ai.Delivery.Abstractions;
using Kontent.Ai.Urls.Delivery.QueryParameters;
using Kontent.Ai.Urls.Delivery.QueryParameters.Filters;
using KontentAiModels;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System;
using static MudBlazor.Colors;

namespace PokemonApp.Components.Pages
{
    public partial class Pokemons : ComponentBase
    {
        [Inject]
        private IDeliveryClient DeliveryClient { get; set; } = default!;
        private bool arrows = true;
        private bool bullets = true;
        private bool enableSwipeGesture = true;
        private bool autocycle = true;
        private Transition transition = Transition.Slide;
        private List<AListOfPokemons> pokemons = new();

        protected override async Task OnInitializedAsync()
        {
            var response = await DeliveryClient.GetItemsAsync<PokemonList>(new EqualsFilter("system.type", "pokemon_list"));
            var list = response.Items.FirstOrDefault();
            if (list != null)
            {
                pokemons = list.Pokemons.ToList();
            }
        }

        public void ShowDetailsClick(string pokemonName)
        {
            // Add debugging to browser console as well
            
            var pokemon = pokemons.FirstOrDefault(f => f.Title == pokemonName);
            if (pokemon != null)
            {
                pokemon.ShowDetails = !pokemon.ShowDetails;
        
            }
        }
    }
}
