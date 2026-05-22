using System.ComponentModel;
using System.Drawing;
//1. Реализация Decorator
public abstract class UIComponentDecorator : IUIComponent
{
    protected readonly IUIComponent _component;
    protected UIComponentDecorator(IUIComponent component) => _component = component;
    public virtual string Id => _component.Id;
    public virtual Rectangle BoundingBox => _component.BoundingBox;
    public virtual void Render(IRenderingContext ctx) => _component.Render(ctx);
    public virtual void SetPosition(Point position) => _component.SetPosition(position);
    public virtual T? FindById<T>(string id) where T : class, IUIComponent
        => _component.FindById<T>(id);
}
//2. Реализация Facade
public interface IUISystemFacade
{
    IContainerComponent CreateDialog(DialogPreset preset, ThemeType theme);
    void ApplyGlobalTheme(ThemeType theme);
    void RenderAllToContext(IRenderingContext ctx);
    void LogCurrentMetrics();
}