using ConsoleCompetitionEngine.Entities;
using ConsoleCompetitionEngine.Enumerators;

namespace ConsoleCompetitionEngine
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var participants = new List<Participant>
            {
                new Participant(1, "John", "Doe"),
                new Participant(2, "John", "Doe"),
                new Participant(3, "John", "Doe")
            };

            var currentParticipant = participants.First();

            var session = new Session(participants);

            session.HandleAction(SessionAction.Start);

            Thread.Sleep(1000);

            session.HandleAction(SessionAction.ConfirmParticipation, participants[0].getId());
        }
    }
}