using TMPro;
using UnityEngine;
namespace DoomInc.Prototype
{
    public sealed class FirstCultivationView : MonoBehaviour
    {
        [SerializeField] private TMP_Text heading, details, actionLabel, tutorialLabel, objective, birthLabel;
        [SerializeField] private UnityEngine.UI.Button cultivate, tutorial, dismissBirth;
        [SerializeField] private UnityEngine.UI.Image progressFill;
        [SerializeField] private GameObject birthPanel;
        [SerializeField] private DialogueView dialogue;
        private PrototypeLaboratoryEntry entry;
        public UnityEngine.UI.Button CultivateButton => cultivate;
        public DialogueView DialogueView => dialogue;
        public UnityEngine.UI.Button TutorialButton => tutorial;
        public void Bind(PrototypeLaboratoryEntry owner)
        {
            entry = owner; dialogue.Bind(owner.Session);
            cultivate.onClick.RemoveAllListeners(); cultivate.onClick.AddListener(() => { var result = entry.Session.Cultivation.Start(entry.SelectedId); entry.Hud.Notify(ResultKey(result)); });
            tutorial.onClick.RemoveAllListeners(); tutorial.onClick.AddListener(() => { bool value = !entry.Session.Progress.TutorialEnabled; PrototypeTutorialSettings.Set(value); entry.Session.Dialogue.SetTutorial(value); });
            dismissBirth.onClick.RemoveAllListeners(); dismissBirth.onClick.AddListener(() => entry.Session.Dialogue.DismissBirth());
        }
        private static string ResultKey(FirstCultivationResult result)
        {
            switch (result)
            {
                case FirstCultivationResult.Accepted: return "first.accepted";
                case FirstCultivationResult.AlreadyStarted: return "first.already_started";
                case FirstCultivationResult.Complete: return "first.complete";
                case FirstCultivationResult.NoMaterial: return "first.no_material";
                case FirstCultivationResult.HoldingLimit: return "first.holding_limit";
                default: return "first.unavailable";
            }
        }
        public void Present()
        {
            if (entry?.Session?.Progress == null) return;
            var s = entry.Session; var d = s.Catalog.Cultivation; var selected = s.Characters.Find(entry.SelectedId); var creature = s.Creatures.Find(entry.SelectedId); var assistant = s.Characters.FindRole(CharacterRole.Assistant);
            dialogue.Present();
            objective.text = WorldHudView.Text(s.Progress.FirstBirthComplete ? "first.objective_done" : s.Cycle == null ? "first.objective_start" : "first.objective_wait");
            tutorialLabel.text = WorldHudView.Text(s.Progress.TutorialEnabled ? "first.tutorial_on" : "first.tutorial_off");
            tutorial.interactable = s.Dialogue.Current == null;
            cultivate.gameObject.SetActive(selected?.Work != null);
            cultivate.interactable = selected?.Work != null && s.Cycle == null && s.Dialogue.Current == null && s.Progress.MeetingComplete;
            actionLabel.text = WorldHudView.Text("first.cultivate");
            cultivate.image.color = s.Progress.HighlightAssistant && s.Cycle == null ? new Color(.55f,.72f,.25f) : new Color(.22f,.58f,.42f);
            heading.text = WorldHudView.Text(selected == null ? creature == null ? "first.select_hint" : "first.mint" : selected.Definition.Role == CharacterRole.Assistant ? "first.assistant" : "first.protagonist");
            details.text = "";
            if (selected != null) details.text = Stats(selected.Health.Current, selected.Stats);
            if (creature != null) details.text = Stats(creature.CurrentHealth, creature.Stats) + "\n" + WorldHudView.Text("first.trait", new { trait = WorldHudView.Text(creature.Stats.TraitId.Length == 0 ? "first.trait_none" : d.Creature.BirthTrait.DisplayNameKey), cost = creature.Definition.HoldingCost });
            if (selected?.Work != null)
            {
                var w = selected.Work; int collected = s.Cycle?.Consumed == true ? d.MaterialCost : s.Items.Find(s.Cycle?.ItemId ?? 0)?.Quantity ?? 0;
                details.text += "\n" + WorldHudView.Text("first.work_rates", new { harvest = selected.HarvestRate, cultivation = selected.CultivationRate });
                details.text += "\n" + WorldHudView.Text(ActivityKey(w.Activity));
                details.text += "\n" + WorldHudView.Text("first.material_progress", new { amount = collected, required = d.MaterialCost });
                details.text += "\n" + WorldHudView.Text("first.cultivation_progress", new { progress = s.Cycle?.Progress ?? 0, required = d.WorkRequired });
                if (w.WaitReason != CultivationWaitReason.None) details.text += "\n" + WorldHudView.Text(WaitKey(w.WaitReason));
            }
            float progress = s.Cycle == null ? 0 : (float)(s.Cycle.Progress / d.WorkRequired);
            progressFill.type = UnityEngine.UI.Image.Type.Simple;
            progressFill.rectTransform.anchorMin = Vector2.zero;
            progressFill.rectTransform.anchorMax = new Vector2(progress, 1);
            progressFill.rectTransform.offsetMin = progressFill.rectTransform.offsetMax = Vector2.zero;
            birthPanel.SetActive(s.Progress.BirthNotificationVisible);
            if (s.Progress.BirthNotificationVisible) birthLabel.text = WorldHudView.Text("first.birth_notification");
        }
        private static string Stats(int health, IndividualStatsState stats) => WorldHudView.Text("first.stats", new { health, maximum = stats.BirthValues.maximumHealth, speed = stats.MovementSpeed });
        private static string ActivityKey(AssistantActivity value)
        {
            switch(value) { case AssistantActivity.FindingMaterial: return "first.finding"; case AssistantActivity.Moving: return "first.moving"; case AssistantActivity.Harvesting: return "first.harvesting"; case AssistantActivity.Cultivating: return "first.cultivating"; case AssistantActivity.WaitingForBirth: return "first.wait_birth"; case AssistantActivity.Complete: return "first.complete"; default: return "first.idle"; }
        }
        private static string WaitKey(CultivationWaitReason value)
        { switch(value) { case CultivationWaitReason.NoMaterial: return "first.no_material"; case CultivationWaitReason.NoPath: return "first.no_path"; case CultivationWaitReason.NoBirthCell: return "first.no_birth_cell"; default: return "first.unavailable"; } }
    }
}
