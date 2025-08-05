using System.Collections;
using System.ComponentModel;
using System.Reflection;

namespace RTWatchM_API.Contracts
{
    public class BaseDataContract
    {
        protected virtual Dictionary<string, string> GetPropertyDictionary()
        {
            Dictionary<string, string> propertyDictionary = new Dictionary<string, string>();

            Type type = this.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo property in properties)
            {
                object value = property.GetValue(this)!;
                if (value == null)
                    continue;
                else
                {
                    if (typeof(IDictionary).IsAssignableFrom(value.GetType()))
                    {
                        Dictionary<string, object> keyValues = (Dictionary<string, object>)value;
                        foreach (var item in keyValues)
                        {
                            propertyDictionary.Add(item.Key, $"{item.Value}");
                        }
                    }
                    else
                    {
                        propertyDictionary.Add(GetKey(property),$"{value}");
                    }
                }
            }

            return propertyDictionary;
        }

        private string GetKey(PropertyInfo property)
        {
            var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
            if (descriptionAttribute != null)
            {
                return descriptionAttribute.Description;
            }
            return property.Name;
        }

        public string GetParamters()
        {
            List<string> values = new List<string>();
            foreach (var item in GetPropertyDictionary())
            {
                values.Add($"{item.Key}={item.Value}");
            }
            return string.Join("&", values);
        }
    }
}
