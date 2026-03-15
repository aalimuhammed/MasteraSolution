namespace Mastera.Application.Abstraction;
public interface IURLServices
{
    string GetProductionUrl();
    string GetStagingUrl();
    string GetLocalUrl();
}