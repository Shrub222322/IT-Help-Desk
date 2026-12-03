
namespace IT_Help_Desk
{
	public class TicketStatusManager
	{
		public bool CanChangeStatus(
			TicketStatus currentStatus,
			TicketStatus newStatus)
		{
			if (currentStatus == TicketStatus.Opened &&
				newStatus == TicketStatus.Approved)
			{
				return true;
			}

			if (currentStatus == TicketStatus.Approved &&
				newStatus == TicketStatus.InProgress)
			{
				return true;
			}

			if (currentStatus == TicketStatus.InProgress &&
				newStatus == TicketStatus.Closed)
			{
				return true;
			}

			return false;
		}
	}
}
