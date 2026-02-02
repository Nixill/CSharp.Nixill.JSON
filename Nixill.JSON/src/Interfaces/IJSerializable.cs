using Nixill.JSON.Structure;

namespace Nixill.JSON.Interfaces;

public interface IJSerializable
{
  public JItem ToJSON();
}

public interface IJDeserializable<T> where T : IJDeserializable<T>
{
  public abstract static T FromJSON(JItem item);
}
