using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;
using Windows.UI;

namespace ChatBox.Converters
{
    public class RoleToMarkdownVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string role)
            {
                return role.Equals("assistant", StringComparison.OrdinalIgnoreCase) 
                    ? Visibility.Visible 
                    : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }

    public class RoleToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string role)
            {
                return role.ToLower() switch
                {
                    "user" => "\uE77B",      // Person icon
                    "assistant" => "\uE8B2",  // Robot/AI icon
                    "system" => "\uE7BA",     // Settings icon
                    _ => "\uE8F3"             // Chat bubble icon
                };
            }
            return "\uE8F3";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }

    public class RoleToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string role)
            {
                return role.ToLower() switch
                {
                    "user" => Color.FromArgb(255, 0, 120, 212),      // #0078D4 Blue
                    "assistant" => Color.FromArgb(255, 88, 166, 255), // #58A6FF Light Blue
                    "system" => Color.FromArgb(255, 255, 140, 0),     // #FF8C00 Orange
                    _ => Color.FromArgb(255, 128, 128, 128)           // Gray
                };
            }
            return Color.FromArgb(255, 128, 128, 128);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }

    public class RoleToUserVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string role)
            {
                return role.Equals("user", StringComparison.OrdinalIgnoreCase)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}

