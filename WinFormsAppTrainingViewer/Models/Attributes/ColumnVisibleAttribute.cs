using System;

namespace WinFormsAppTrainingViewer.Models.Attributes
{
    public class ColumnVisibleAttribute : Attribute
    {
        public bool Value { get; }
        public ColumnVisibleAttribute(bool value) { Value = value; }
    }
}