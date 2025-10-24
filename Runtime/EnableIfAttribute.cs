using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MADev
{
    public class EnableIfAttribute : PropertyAttribute
    {
        public string FieldName { get; set; } = string.Empty;

        public EnableIfAttribute(string fieldName)
        {
            FieldName = fieldName;
        }
    }
}
