using ProjetoPUCRSAPI.Interfaces;
using ProjetoPUCRSAPI.Models;

namespace ProjetoPUCRSAPI.Services
{
    public class ImpactoAmbientalRepository : IImpactoAmbientalRepository
    {
        private List<ImpactoAmbiental> _todoList;

        public ImpactoAmbientalRepository()
        {
            InitializeData();
        }

        public IEnumerable<ImpactoAmbiental> All
        {
            get { return _todoList; }
        }

        public bool DoesItemExist(string id)
        {
            return _todoList.Any(item => item.ID == id);
        }

        public ImpactoAmbiental Find(string id)
        {
            return _todoList.FirstOrDefault(item => item.ID == id);
        }

        public void Insert(ImpactoAmbiental item)
        {
            _todoList.Add(item);
        }

        public void Update(ImpactoAmbiental item)
        {
            var todoItem = this.Find(item.ID);
            var index = _todoList.IndexOf(todoItem);
            _todoList.RemoveAt(index);
            _todoList.Insert(index, item);
        }

        public void Delete(string id)
        {
            _todoList.Remove(this.Find(id));
        }

        private void InitializeData()
        {
            _todoList = new List<ImpactoAmbiental>();

            var todoItem1 = new ImpactoAmbiental
            {
                ID = "6bb8a868-dba1-4f1a-93b7-24ebce87e243",
                Name = "Learn app development",
                Notes = "Take Microsoft Learn Courses",
                Done = true
            };

            var todoItem2 = new ImpactoAmbiental
            {
                ID = "b94afb54-a1cb-4313-8af3-b7511551b33b",
                Name = "Develop apps",
                Notes = "Use Visual Studio and Visual Studio Code",
                Done = false
            };

            var todoItem3 = new ImpactoAmbiental
            {
                ID = "ecfa6f80-3671-4911-aabe-63cc442c1ecf",
                Name = "Publish apps",
                Notes = "All app stores",
                Done = false,
            };

            _todoList.Add(todoItem1);
            _todoList.Add(todoItem2);
            _todoList.Add(todoItem3);
        }
    }
}
