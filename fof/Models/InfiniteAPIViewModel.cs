using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace fof.Models
{
    //public class Airline
    //{
    //    public string AirlineId { get; set; }
    //    public string AirlineName { get; set; }
    //    public int SkytraxRating { get; set; }
    //}

    public class BaggageAllowance
    {
        public int NumberOfPieces { get; set; }
    }

    public class Cabin
    {
        public string CabinId { get; set; }
        public string CabinName { get; set; }
        public bool? IsPremium { get; set; }
        public int? DisplayOrder { get; set; }
        public string GenericCabinId { get; set; }
        public string AirlineCabinId { get; set; }
    }

    public class Currency
    {
        public string CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySymbol { get; set; }
        public int DecimalPlaces { get; set; }
    }

    public class Fare
    {
        public string FareId { get; set; }
        public string ClassId { get; set; }
        public string CabinId { get; set; }
        public int Seats { get; set; }
        public string FareBasisCode { get; set; }
        public string FareFamilyId { get; set; }
        public BaggageAllowance BaggageAllowance { get; set; }
        public bool? BreakPoint { get; set; }
    }

    public class FareFamily
    {
        public string FareFamilyId { get; set; }
        public string FareFamilyName { get; set; }
        public string FareFamilyDescription { get; set; }
        public string ValidatingAirlineId { get; set; }
        public List<ServiceReference> ServiceReferences { get; set; }
    }

    public class FareFamilyService
    {
        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public List<string> AirlineIds { get; set; }
        public string ServiceGroupId { get; set; }
        public string ServiceClassificationId { get; set; }
        public string ServiceSubGroupId { get; set; }
    }

    public class FareSubType
    {
        public string FareSubTypeId { get; set; }
        public string FareSubTypeName { get; set; }
    }

    public class FareType
    {
        public string FareTypeId { get; set; }
        public string FareTypeName { get; set; }
    }

    public class Flight
    {
        public string FlightId { get; set; }
        public string DepartureAirportId { get; set; }
        public string ArrivalAirportId { get; set; }
        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }
        public DateTime DepartureDateTimeUtc { get; set; }
        public DateTime ArrivalDateTimeUtc { get; set; }
        public string FlightNumber { get; set; }
        public string MarketingAirlineId { get; set; }
        public string OperatingAirlineId { get; set; }
        public string FlightDuration { get; set; }
        public string AircraftType { get; set; }
        public string DepartureTerminal { get; set; }
        public string ArrivalTerminal { get; set; }
        public List<Cabin> Cabins { get; set; }
        public List<object> Stops { get; set; }
    }

    public class GlobalDistributionSystem
    {
        public string GdsId { get; set; }
        public string ExternalGdsName { get; set; }
    }

    public class Location
    {
        public string AirportId { get; set; }
        public string AirportName { get; set; }
    }

    public class LowFareResult
    {
        public Currency Currency { get; set; }
        public List<Location> Locations { get; set; }
        public List<Airline> Airlines { get; set; }
        public List<Cabin> Cabins { get; set; }
        public List<PassengerType> PassengerTypes { get; set; }
        public List<RevenueStream> RevenueStreams { get; set; }
        public List<FareType> FareTypes { get; set; }
        public List<FareSubType> FareSubTypes { get; set; }
        public List<Flight> Flights { get; set; }
        public List<RouteGroup> RouteGroups { get; set; }
        public List<Recommendation> Recommendations { get; set; }
        public List<RecommendationGroup> RecommendationGroups { get; set; }
        public List<FareFamily> FareFamilies { get; set; }
        public List<FareFamilyService> FareFamilyServices { get; set; }
        public List<object> ServiceAttributes { get; set; }
        public List<ServiceStatus> ServiceStatuses { get; set; }
        public List<ServiceClassification> ServiceClassifications { get; set; }
        public List<ServiceGroup> ServiceGroups { get; set; }
        public List<ServiceSubGroup> ServiceSubGroups { get; set; }
        public List<GlobalDistributionSystem> GlobalDistributionSystems { get; set; }
        public List<object> Discounts { get; set; }
    }

    public class Passenger
    {
        public string RequestedTypeId { get; set; }
        public string PricedTypeId { get; set; }
        public int TypeCount { get; set; }
        public double Fare { get; set; }
        public double Total { get; set; }
        public List<Fare> Fares { get; set; }
    }

    public class PassengerType
    {
        public string PassengerTypeId { get; set; }
        public string PassengerTypeName { get; set; }
    }

    public class Recommendation
    {
        public string RecommendationId { get; set; }
        public string FareTypeId { get; set; }
        public string FareSubTypeId { get; set; }
        public string RevenueStreamId { get; set; }
        public string ValidatingAirlineId { get; set; }
        public DateTime TicketingDeadline { get; set; }
        public List<RouteCombination> RouteCombinations { get; set; }
        public List<Passenger> Passengers { get; set; }
        public List<object> FareDetails { get; set; }
        public double Fare { get; set; }
        public double Total { get; set; }
        public List<string> FareFamilyIds { get; set; }
        public string Routing { get; set; }
        public string GdsId { get; set; }
    }

    public class RecommendationGroup
    {
        public string RecommendationId { get; set; }
        public string RouteCombinationId { get; set; }
        public string RecommendationTypeId { get; set; }
        public string RecommendationGroupTypeId { get; set; }
    }

    public class RevenueStream
    {
        public string RevenueStreamId { get; set; }
        public string RevenueStreamName { get; set; }
    }

    public class InfiniteAPIViewModel
    {
        public LowFareResult LowFareResult { get; set; }
        public List<object> ResponseInfos { get; set; }
        public string RequestId { get; set; }
        public ServiceContext ServiceContext { get; set; }
    }

    public class Route
    {
        public string RouteId { get; set; }
        public string Routing { get; set; }
        public List<string> FlightIds { get; set; }
    }

    public class RouteCombination
    {
        public string RouteCombinationId { get; set; }
        public List<string> RouteIds { get; set; }
    }

    public class RouteGroup
    {
        public string RequestedFlightId { get; set; }
        public List<Route> Routes { get; set; }
        public int RouteGroupId { get; set; }
        public bool IsInbound { get; set; }
    }

    public class ServiceClassification
    {
        public string TypeId { get; set; }
        public string TypeName { get; set; }
    }

    public class ServiceContext
    {
        public string ContextId { get; set; }
    }

    public class ServiceGroup
    {
        public string TypeId { get; set; }
        public string TypeName { get; set; }
    }

    public class ServiceReference
    {
        public string ServiceId { get; set; }
        public string ServiceStatusId { get; set; }
    }

    public class ServiceStatus
    {
        public string StatusId { get; set; }
        public string InternalStatusName { get; set; }
    }

    public class ServiceSubGroup
    {
        public string TypeId { get; set; }
        public string TypeName { get; set; }
    }
}