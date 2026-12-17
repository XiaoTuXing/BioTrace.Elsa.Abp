using System;
using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Attributes;
using Elsa.Workflows.Models;

namespace BioTrace.Elsa.Abp.Workflows;

[Activity("BioTrace", "Borrowing", "Reminds the librarian when a borrowed book passes its due date.")]
public class BorrowOverdueReminderActivity : CodeActivity
{
    [Input(Description = "Extra days to wait after the due date before reminding.")]
    public Input<int> GraceDays { get; set; } = new(0);

    protected override void Execute(ActivityExecutionContext context)
    {
        var dueDate = context.ExpressionExecutionContext.GetInput<DateTime?>("DueDate");
        if (dueDate == null)
        {
            Console.WriteLine("[Borrowing] Overdue reminder skipped: no DueDate input.");
            return;
        }

        var remindAt = new DateTimeOffset(dueDate.Value.Date.AddDays(GraceDays.Get(context) + 1), TimeSpan.Zero);
        if (remindAt <= DateTimeOffset.UtcNow)
        {
            Report(context, dueDate.Value);
            return;
        }

        context.DelayUntil(remindAt, OnReminderAsync);
    }

    private ValueTask OnReminderAsync(ActivityExecutionContext context)
    {
        Report(context, context.ExpressionExecutionContext.GetInput<DateTime?>("DueDate") ?? DateTime.MinValue);
        return ValueTask.CompletedTask;
    }

    private static void Report(ActivityExecutionContext context, DateTime dueDate)
    {
        var requestId = context.ExpressionExecutionContext.GetInput<string>("BorrowRequestId");
        Console.WriteLine($"[Borrowing] Overdue reminder: request {requestId} was due on {dueDate:yyyy-MM-dd}.");
    }
}
