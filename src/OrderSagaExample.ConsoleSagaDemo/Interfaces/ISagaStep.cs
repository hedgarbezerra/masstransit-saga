using OrderSagaExample.ConsoleSagaDemo.Models;

namespace OrderSagaExample.ConsoleSagaDemo.Interfaces;

public interface ISagaStep
{
    string StepName { get; }
    Task<bool> ExecuteAsync(UserRegistrationSagaState state);
    Task<bool> CompensateAsync(UserRegistrationSagaState state);
}
