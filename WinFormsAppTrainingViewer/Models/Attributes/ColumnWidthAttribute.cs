using System;

namespace WinFormsAppTrainingViewer.Models.Attributes
{
    public class ColumnWidthAttribute : Attribute
    {
        public int Value { get; }
        public ColumnWidthAttribute(int value) { Value = value; }
    }
}