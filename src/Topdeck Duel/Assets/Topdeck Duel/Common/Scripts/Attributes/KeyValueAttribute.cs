using UnityEngine;

namespace Project.Common.Attributes
{
	public class KeyValueAttribute : PropertyAttribute
	{
		public readonly string PropertyName;

		public KeyValueAttribute(string propertyName)
		{
			PropertyName = propertyName;
		}
	}
}