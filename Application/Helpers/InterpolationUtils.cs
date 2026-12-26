namespace Application.Helpers
{
	public static class InterpolationUtils
	{
		public static double LinearInterpolation(double fx1,
												double fx2,
												double x, double x1, double x2)
		{
			return fx1 + (fx2 - fx1) * (x - x1) / (x2 - x1);
		}
		
		public static double BilinearInterpolation(double fx1y1,
													double fx2y1,
													double fx1y2,
													double fx2y2,
													double x, double x1, double x2,
													double y, double y1, double y2)
		{
			double fxy1 = fx1y1 + (fx2y1 - fx1y1) * (x - x1) / (x2 - x1);
			double fxy2 = fx1y2 + (fx2y2 - fx1y2) * (x - x1) / (x2 - x1);

			return fxy1 + (fxy2 - fxy1) * (y - y1) / (y2 - y1);
		}
	}
}
