namespace QueueSimulator.Web.Services;
/// <summary>
/// How a Uniform or Gamma process is given in the question.
/// Parameters: a and b (Uniform) or k and θ (Gamma); the mean is calculated from them.
/// MeanAndSpread: the mean time with a spread value (σ, σ², k, Ca…).
/// Every process is entered as a mean time; rates are never typed in.
/// </summary>
public enum ParameterEntry { Parameters, MeanAndSpread }
