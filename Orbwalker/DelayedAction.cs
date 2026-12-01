using FFXIVClientStructs.FFXIV.Client.Game;
using static FFXIVClientStructs.FFXIV.Client.Game.ActionManager;
namespace Orbwalker;

internal unsafe class DelayedAction
{
    internal uint extraParam, comboRouteId;
    internal UseActionMode mode;
    internal bool* outOptAreaTargeted;
    internal uint actionId;
    internal long execAt;
    internal ulong targetId;
    internal ActionType type;

    internal DelayedAction(uint actionId, ActionType type, long execAt, ulong targetId, uint extraParam, ActionManager.UseActionMode mode, uint comboRouteId, bool* outOptAreaTargeted)
    {
        this.actionId = actionId;
        this.execAt = execAt;
        this.targetId = targetId;
        this.extraParam = extraParam;
        this.mode = mode;
        this.comboRouteId = comboRouteId;
        this.outOptAreaTargeted = outOptAreaTargeted;
        this.type = type;
        PluginLog.Debug($"Generated delayed action: {this}");
    }

    internal void Use()
    {
        P.Memory.UseActionHook.Original.Invoke(ActionManager.Instance(), type, actionId, targetId, extraParam, mode, comboRouteId, outOptAreaTargeted);
    }

    public override string ToString() => $"[id={actionId}, type={type}, execAt={execAt}, target={targetId:X16}, a5={extraParam}, a6={mode}, a7={comboRouteId}, a8={(nint)outOptAreaTargeted:X16}]";
}
