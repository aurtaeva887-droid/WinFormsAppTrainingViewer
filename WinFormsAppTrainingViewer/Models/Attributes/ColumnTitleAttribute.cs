using System;

namespace WinFormsAppTrainingViewer.Models.Attributes
{
    public class ColumnTitleAttribute : Attribute
    {
        public string Value { get; }
        public ColumnTitleAttribute(string value) { Value = value; }
    }
}