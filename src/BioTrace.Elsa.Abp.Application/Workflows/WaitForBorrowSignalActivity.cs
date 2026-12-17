using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Attributes;
using Elsa.Workflows.Models;

namespace BioTrace.Elsa.Abp.Workflows;

[Activity("BioTrace", "Borrowing", "Suspends the workflow until an external bookmark signal arrives.")]
public class WaitForBorrowSignalActivity : CodeActivity
{
    [Input(Description = "The bookmark name to wait for.")]
    public Input<string> SignalName { get; set; } = default!;

    protected override void Execute(ActivityExecutionContext context)
    {
        var signalName = SignalName.Get(context);

        context.CreateBookmark(new CreateBookmarkArgs
        {
            BookmarkName = signalName
        });
    }
}
