namespace DigiBank_Business
{
    public class Controller
    {
        private List<Visitor> _memberList;
        public Controller()
        {
            _memberList = new List<Visitor>();
        }

        public void AddMember(Visitor aMember)
        {
            _memberList.Add(aMember);
        }
        public List<Visitor> GetMembers()
        { return _memberList; }

        public void RemoveMember(Visitor aMember)
        {
            _memberList.Remove(aMember);
        }
    }
}
