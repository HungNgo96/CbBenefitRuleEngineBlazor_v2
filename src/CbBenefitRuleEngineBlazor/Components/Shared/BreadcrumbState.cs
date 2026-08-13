using Microsoft.AspNetCore.Components;

namespace CbBenefitRuleEngineBlazor.Components.Shared;

public sealed class BreadcrumbState
{
    private object? owner;

    public RenderFragment? Content { get; private set; }

    public event Action? Changed;

    public void Set(object owner, RenderFragment content)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(content);

        this.owner = owner;
        Content = content;
        Changed?.Invoke();
    }

    public void Clear(object owner)
    {
        if (!ReferenceEquals(this.owner, owner))
        {
            return;
        }

        this.owner = null;
        Content = null;
        Changed?.Invoke();
    }
}
