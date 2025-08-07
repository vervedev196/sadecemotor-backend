namespace SadeceMotor.Shared.Extensions;

public static class ObjectExtensions
{
    public static void CopyProperties(object source, object destination)
    {
        var sourceProps = source.GetType().GetProperties();
        var destProps = destination.GetType().GetProperties();

        foreach (var sourceProp in sourceProps)
        {
            var destProp = destProps.FirstOrDefault(p => p.Name == sourceProp.Name && p.PropertyType == sourceProp.PropertyType);
            if (destProp != null)
            {
                destProp.SetValue(destination, sourceProp.GetValue(source, null), null);
            }
        }
    }
}