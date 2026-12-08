namespace ConsoleCompetitionEngine.Entities
{
    public class Participant
    {
        private int _id;

        private string _firstName;

        private string _lastName;

        public Participant(int id, string firstName, string lastName)
        {
            _id = id;
            _firstName = firstName;
            _lastName = lastName;
        }

        public int getId()
        {
            return _id;
        }
    }
}
