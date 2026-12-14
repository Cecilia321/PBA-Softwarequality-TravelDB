using TravelApp.BusinessLogic.Auth;
using TravelApp.BusinessLogic.DTOs.Pagination;
using TravelApp.BusinessLogic.DTOs.Trips;
using TravelApp.BusinessLogic.Handlers.Trips.TripCity;
using TravelApp.BusinessLogic.Interfaces;

namespace TravelApp.BusinessLogic.Handlers.Trips.GetTrip
{
    /// <summary>Returns trip summaries for the current user.</summary>
    public class GetTripsHandler
    {
        private readonly ITripRepository _trips;
        private readonly ICurrentUser _currentUser;

        /// <summary>Initializes a new instance of the <see cref="GetTripsHandler"/> class.</summary>
        /// <param name="trips">The trips repository.</param>
        /// <param name="currentUser">The current logged-in user.</param>
        public GetTripsHandler(ITripRepository trips, ICurrentUser currentUser)
        {
            _trips = trips;
            _currentUser = currentUser;
        }

        /// <summary>Returns the current user's trips, optionally filtered by country or continent.</summary>
        /// <param name="countryId">The country identifier to filter by, or <see langword="null"/> for all countries.</param>
        /// <param name="continentId">The continent identifier to filter by, or <see langword="null"/> for all continents.</param>
        /// <param name="pageNumber">The page number for pagination, starting from 1.</param>
        /// <param name="userId">The trip owner. When omitted, the current user is used.</param>
        /// <returns>The matching trip summaries.</returns>
        public async Task<PagedResultDTO<GetTripsResponse>> GetTripsAsync(int? countryId = null, int? continentId = null, int pageNumber = 1, int? userId = null)
        {
            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Sidetal skal være 1 eller højere.");
            }
            const int pageSize = 10; // Fixed page size for simplicity; can be made configurable if needed.

            int tripOwnerId = userId ?? _currentUser.UserId;
            AccessRules.RequireCurrentUserIsOwnerOrAdmin(_currentUser, tripOwnerId, "Du kan ikke se en anden brugers rejser.");

            PagedResultDTO<TripSummaryDTO> trips = await _trips.GetSummariesByUserAsync(tripOwnerId, countryId, continentId, pageNumber, pageSize);
            List<TripSummaryDTO> ownedTrips = trips.Items.Where(trip => trip.UserId == tripOwnerId).ToList();

            if (ownedTrips.Count == 0)
            {
                return new PagedResultDTO<GetTripsResponse>
                {
                    Items = new List<GetTripsResponse>(),
                    TotalCount = 0,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            return new PagedResultDTO<GetTripsResponse>
            {
                Items = ownedTrips.Select(trip => new GetTripsResponse
                {
                    Id = trip.Id,
                    StartDate = trip.StartDate,
                    EndDate = trip.EndDate,
                    DurationDays = TripRules.CountInclusiveDurationDays(trip.StartDate, trip.EndDate),
                    IsCompleted = trip.IsCompleted,
                    Status = trip.Status,
                    PlanNotes = trip.PlanNotes,
                    ExperienceNotes = trip.ExperienceNotes,

                    Cities = trip.Cities.Select(city => new GetTripsCityResponse
                    {
                        Id = city.Id,
                        Name = city.Name
                    }).ToList()
                }).ToList(),

                TotalCount = trips.TotalCount,
                PageNumber = trips.PageNumber,
                PageSize = trips.PageSize
            };
        }
    }
}
