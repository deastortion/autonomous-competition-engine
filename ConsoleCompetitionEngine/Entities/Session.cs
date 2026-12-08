using ConsoleCompetitionEngine.Enumerators;
using ConsoleCompetitionEngine.Exceptions;

namespace ConsoleCompetitionEngine.Entities
{
    public class Session
    {
        private SessionState _state;

        private List<Participant> _participants;

        private Participant? _currentParticipant;

        private int _currentParticipantIndex;

        public Session(List<Participant> participants)
        {
            _state = SessionState.Created;
            _participants = new List<Participant>(participants);
            _currentParticipantIndex = 0;

            Console.WriteLine("Session: " + _state.ToString());
        }

        public void HandleAction(SessionAction action, int? participantId = null)
        {
            Console.WriteLine(participantId);
            switch (_state)
            {
                case SessionState.Created:
                    if (action != SessionAction.Start)
                    {
                        throw new InvalidActionInStateException("Invalid action in state!");
                    }

                    if (_participants.Count == 0)
                    {
                        throw new InvalidParticipantCountException("Invalid number of participants!");
                    }

                    _currentParticipant = _participants.First();

                    _state = SessionState.AwaitingParticipantConfirmation;

                    break;

                case SessionState.AwaitingParticipantConfirmation:
                    if (action != SessionAction.ConfirmParticipation)
                    {
                        throw new InvalidActionInStateException("Invalid action in state!");
                    }

                    if (_currentParticipant == null || _currentParticipant.getId() != participantId)
                    {
                        throw new InvalidOperationException("Invalid participant confirmation!");
                    }

                    _state = SessionState.Completed;

                    break;

                default:
                    throw new InvalidActionException("Invalid session action!");
            }

            Console.WriteLine("Session: " + _state.ToString());
        }

    }
}