using Domain.Entities.HeatCalc;
using Domain.Enums.HeatCalc;

namespace WebApplication.Models.Requests.HeatCalc
{
	public class DesignTemperatureDifferenceRequest
	{
		public StructureType StructureType { get; set; }
		public int DesignTemperatureDifferenceId { get; set; }
		public double Temperature { get; set; }
		public double Humidity { get; set; }
	}
}
