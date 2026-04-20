using ProjetoPUCRSAPI.Models;

namespace ProjetoPUCRSAPI.Interfaces
{
    public interface IImpactoAmbientalRepository
    {
        bool DoesItemExist(string id);
        IEnumerable<ImpactoAmbiental> All { get; }
        ImpactoAmbiental Find(string id);
        void Insert(ImpactoAmbiental item);
        void Update(ImpactoAmbiental item);
        void Delete(string id);
    }
}
