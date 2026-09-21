using FFXIVClientStructs.FFXIV.Client.Game;
namespace Orbwalker;

internal unsafe class DelayedAction
{
    private const long MaxDelayMilliseconds = 1000;

    internal uint a5, a6, a7;
    internal uint actionId;
    internal long expiresAt;
    internal long targetId;
    internal ActionType type;

    internal DelayedAction(uint actionId, ActionType type, long targetId, uint a5, uint a6, uint a7)
    {
        this.actionId = actionId;
        expiresAt = Environment.TickCount64 + MaxDelayMilliseconds;
        this.targetId = targetId;
        this.a5 = a5;
        this.a6 = a6;
        this.a7 = a7;
        this.type = type;
        PluginLog.Debug($"Generated delayed action: {this}");
    }

    internal bool IsExpired => Environment.TickCount64 >= expiresAt;

    internal void Use(ActionManager* actionManager)
    {
        P.Memory.UseActionHook.Original.Invoke(actionManager, type, actionId, targetId, a5, a6, a7, null);
    }

    public override string ToString() => $"[id={actionId}, type={type}, expiresAt={expiresAt}, target={targetId:X16}, a5={a5}, a6={a6}, a7={a7}]";
}
