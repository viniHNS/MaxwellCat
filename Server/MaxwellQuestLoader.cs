using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Image;
using SPTarkov.Server.Core.Services.Modding.Custom;

namespace MaxwellCat;

// Registers Therapist's "Nine Lives" quest. The client plugin shows Maxwell in the hideout
// once this quest is completed, so the quest id in db/maxwell_quest.json must not change.
[Injectable(TypePriority = OnLoadOrder.Preload + 3)]
public class MaxwellQuestLoader(
    CustomQuestService customQuestService,
    ImageRouterService imageRouterService,
    ModHelper modHelper,
    LocaleTable localeTable
) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var folder = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var definition = modHelper.GetJsonDataFromFile<NewQuestDetails>(folder, "db/maxwell_quest.json");

        // The native service only registers the languages supplied by the mod.
        // Supply English for every other installed language.
        foreach (var language in localeTable.Global.Keys)
            definition.Locales.TryAdd(language, definition.Locales["en"]);

        var result = customQuestService.CreateQuest(definition);
        if (!result.Success)
            throw new InvalidOperationException($"Could not register the Maxwell quest: {string.Join("; ", result.Errors)}");

        // Image routes are looked up in lower case and without the file extension.
        imageRouterService.AddRoute(
            $"/files/quest/icon/{definition.NewQuest.Id}".ToLowerInvariant(),
            Path.Combine(folder, "db", "maxwell_quest.jpg"));

        return Task.CompletedTask;
    }
}
