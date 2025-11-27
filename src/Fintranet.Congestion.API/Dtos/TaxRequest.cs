using Fintranet.Congestion.Domain;
// Request DTO
public record TaxRequest(string City, VehicleType VehicleType, DateTime[] Dates);
