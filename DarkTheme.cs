using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;

namespace SystemMonitor
{
    /// <summary>Мінімалістична чорна тема для службових вікон (налаштування, статистика): чорний фон, тонкі лінії, зелений акцент.</summary>
    internal static class DarkTheme
    {
        const string Xaml = """
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
  <SolidColorBrush x:Key="Surface" Color="#0F0F0F"/>
  <SolidColorBrush x:Key="Hover" Color="#1A1A1A"/>
  <SolidColorBrush x:Key="Line" Color="#262626"/>
  <SolidColorBrush x:Key="Line2" Color="#3A3A3A"/>
  <SolidColorBrush x:Key="Text" Color="#E8E8E8"/>
  <SolidColorBrush x:Key="Muted" Color="#8A8A8A"/>
  <SolidColorBrush x:Key="Accent" Color="#6EE7A1"/>

  <Style x:Key="SliderFillBtn" TargetType="RepeatButton">
    <Setter Property="Template"><Setter.Value><ControlTemplate TargetType="RepeatButton"><Border Height="3" CornerRadius="2" Background="{StaticResource Accent}" VerticalAlignment="Center"/></ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style x:Key="SliderEmptyBtn" TargetType="RepeatButton">
    <Setter Property="Template"><Setter.Value><ControlTemplate TargetType="RepeatButton"><Border Background="Transparent"/></ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style x:Key="SliderThumb" TargetType="Thumb">
    <Setter Property="Template"><Setter.Value><ControlTemplate TargetType="Thumb"><Ellipse Width="14" Height="14" Fill="#FFFFFF" Stroke="{StaticResource Accent}" StrokeThickness="2"/></ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style x:Key="ComboToggle" TargetType="ToggleButton">
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="ToggleButton">
        <Border x:Name="b" Background="{StaticResource Surface}" BorderBrush="{StaticResource Line}" BorderThickness="1" CornerRadius="8">
          <Path HorizontalAlignment="Right" Margin="0,0,12,0" VerticalAlignment="Center" Data="M0,0 L4,4 L8,0" Stroke="{StaticResource Muted}" StrokeThickness="1.6"/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property="IsMouseOver" Value="True"><Setter TargetName="b" Property="BorderBrush" Value="{StaticResource Accent}"/></Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="TabControl">
    <Setter Property="Background" Value="Transparent"/>
    <Setter Property="BorderThickness" Value="0"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="TabControl">
        <Grid>
          <Grid.RowDefinitions><RowDefinition Height="Auto"/><RowDefinition Height="*"/></Grid.RowDefinitions>
          <TabPanel IsItemsHost="True" Grid.Row="0" Margin="0,0,0,10"/>
          <ContentPresenter Grid.Row="1" ContentSource="SelectedContent"/>
        </Grid>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>
  <Style TargetType="TabItem">
    <Setter Property="Foreground" Value="{StaticResource Muted}"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="TabItem">
        <Border x:Name="b" Padding="14,8" Margin="0,0,4,0" BorderThickness="0,0,0,2" BorderBrush="Transparent" Background="Transparent" Cursor="Hand">
          <ContentPresenter ContentSource="Header" TextElement.Foreground="{TemplateBinding Foreground}"/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property="IsMouseOver" Value="True"><Setter Property="Foreground" Value="{StaticResource Text}"/></Trigger>
          <Trigger Property="IsSelected" Value="True">
            <Setter Property="Foreground" Value="{StaticResource Text}"/>
            <Setter TargetName="b" Property="BorderBrush" Value="{StaticResource Accent}"/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="Button">
    <Setter Property="Foreground" Value="{StaticResource Text}"/>
    <Setter Property="Background" Value="{StaticResource Surface}"/>
    <Setter Property="BorderBrush" Value="{StaticResource Line}"/>
    <Setter Property="BorderThickness" Value="1"/>
    <Setter Property="Padding" Value="12,6"/>
    <Setter Property="Cursor" Value="Hand"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="Button">
        <Border x:Name="b" Background="{TemplateBinding Background}" BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="{TemplateBinding BorderThickness}" CornerRadius="8" Padding="{TemplateBinding Padding}">
          <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property="IsMouseOver" Value="True">
            <Setter TargetName="b" Property="BorderBrush" Value="{StaticResource Accent}"/>
            <Setter TargetName="b" Property="Background" Value="{StaticResource Hover}"/>
          </Trigger>
          <Trigger Property="IsPressed" Value="True"><Setter TargetName="b" Property="Background" Value="{StaticResource Line}"/></Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="CheckBox">
    <Setter Property="Foreground" Value="{StaticResource Text}"/>
    <Setter Property="Cursor" Value="Hand"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="CheckBox">
        <StackPanel Orientation="Horizontal" Background="Transparent">
          <Border x:Name="bx" Width="18" Height="18" CornerRadius="5" BorderThickness="1" BorderBrush="{StaticResource Line2}" Background="{StaticResource Surface}" VerticalAlignment="Center">
            <Path x:Name="ck" Data="M3.5,8.5 L7,12 L13.5,5" Stroke="{StaticResource Accent}" StrokeThickness="2" StrokeStartLineCap="Round" StrokeEndLineCap="Round" StrokeLineJoin="Round" Visibility="Collapsed"/>
          </Border>
          <ContentPresenter Margin="10,0,0,0" VerticalAlignment="Center"/>
        </StackPanel>
        <ControlTemplate.Triggers>
          <Trigger Property="IsMouseOver" Value="True"><Setter TargetName="bx" Property="BorderBrush" Value="{StaticResource Accent}"/></Trigger>
          <Trigger Property="IsChecked" Value="True">
            <Setter TargetName="ck" Property="Visibility" Value="Visible"/>
            <Setter TargetName="bx" Property="BorderBrush" Value="{StaticResource Accent}"/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="Slider">
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="Slider">
        <Grid Height="22" Background="Transparent">
          <Border Height="3" CornerRadius="2" Background="{StaticResource Line2}" VerticalAlignment="Center"/>
          <Track x:Name="PART_Track">
            <Track.DecreaseRepeatButton><RepeatButton Command="Slider.DecreaseLarge" Style="{StaticResource SliderFillBtn}"/></Track.DecreaseRepeatButton>
            <Track.Thumb><Thumb Style="{StaticResource SliderThumb}"/></Track.Thumb>
            <Track.IncreaseRepeatButton><RepeatButton Command="Slider.IncreaseLarge" Style="{StaticResource SliderEmptyBtn}"/></Track.IncreaseRepeatButton>
          </Track>
        </Grid>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="ComboBox">
    <Setter Property="Foreground" Value="{StaticResource Text}"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="ComboBox">
        <Grid>
          <ToggleButton x:Name="tb" ClickMode="Press" Focusable="False" Style="{StaticResource ComboToggle}"
                        IsChecked="{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}"/>
          <ContentPresenter IsHitTestVisible="False" Margin="12,7,30,7" VerticalAlignment="Center" HorizontalAlignment="Left"
                            Content="{TemplateBinding SelectionBoxItem}" ContentTemplate="{TemplateBinding SelectionBoxItemTemplate}"/>
          <Popup IsOpen="{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}}" Placement="Bottom" AllowsTransparency="True" Focusable="False" PopupAnimation="Fade">
            <Border MinWidth="{Binding ActualWidth, RelativeSource={RelativeSource TemplatedParent}}" Margin="0,4,0,0" Background="{StaticResource Surface}" BorderBrush="{StaticResource Line2}" BorderThickness="1" CornerRadius="8">
              <ScrollViewer><StackPanel IsItemsHost="True"/></ScrollViewer>
            </Border>
          </Popup>
        </Grid>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>
  <Style TargetType="ComboBoxItem">
    <Setter Property="Foreground" Value="{StaticResource Text}"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="ComboBoxItem">
        <Border x:Name="b" Background="Transparent" Padding="12,7" CornerRadius="6" Margin="3">
          <ContentPresenter/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property="IsHighlighted" Value="True"><Setter TargetName="b" Property="Background" Value="{StaticResource Hover}"/></Trigger>
          <Trigger Property="IsSelected" Value="True"><Setter Property="Foreground" Value="{StaticResource Accent}"/></Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="TextBox">
    <Setter Property="Foreground" Value="{StaticResource Text}"/>
    <Setter Property="CaretBrush" Value="{StaticResource Accent}"/>
    <Setter Property="SelectionBrush" Value="#556EE7A1"/>
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="TextBox">
        <Border x:Name="b" Background="{StaticResource Surface}" BorderBrush="{StaticResource Line}" BorderThickness="1" CornerRadius="8" Padding="8,5">
          <ScrollViewer x:Name="PART_ContentHost"/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="b" Property="BorderBrush" Value="{StaticResource Accent}"/></Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>

  <Style TargetType="ScrollBar">
    <Setter Property="Template"><Setter.Value>
      <ControlTemplate TargetType="ScrollBar">
        <Grid Width="10" Background="Transparent">
          <Track x:Name="PART_Track" IsDirectionReversed="True">
            <Track.DecreaseRepeatButton><RepeatButton Command="ScrollBar.PageUpCommand" Style="{StaticResource SliderEmptyBtn}"/></Track.DecreaseRepeatButton>
            <Track.Thumb>
              <Thumb><Thumb.Template><ControlTemplate TargetType="Thumb"><Border Margin="2,0" CornerRadius="3" Background="{StaticResource Line2}"/></ControlTemplate></Thumb.Template></Thumb>
            </Track.Thumb>
            <Track.IncreaseRepeatButton><RepeatButton Command="ScrollBar.PageDownCommand" Style="{StaticResource SliderEmptyBtn}"/></Track.IncreaseRepeatButton>
          </Track>
        </Grid>
      </ControlTemplate>
    </Setter.Value></Setter>
  </Style>
</ResourceDictionary>
""";

        public static void Apply(Window w)
        {
            try
            {
                ResourceDictionary d = (ResourceDictionary)XamlReader.Parse(Xaml);
                w.Resources.MergedDictionaries.Add(d);
                // чорний фон ставимо лише якщо тема завантажилась, інакше світлі елементи стали б нечитабельними
                w.Background = Brushes.Black;
                w.Foreground = Util.Brush("#E8E8E8");
                w.FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");
                w.FontSize = 13;
            }
            catch (Exception ex) { Log.Write("темна тема: " + ex.Message); return; }

            w.SourceInitialized += delegate
            {
                try
                {
                    IntPtr h = new WindowInteropHelper(w).Handle;
                    Native.SetDwmInt(h, Native.DWMWA_USE_IMMERSIVE_DARK_MODE, 1);   // темний заголовок вікна
                    Native.SetDwmInt(h, 35, 0x000000);   // колір заголовка (Windows 11)
                    Native.SetDwmInt(h, 36, 0xE8E8E8);   // колір тексту заголовка
                    Native.SetDwmInt(h, 34, 0x262626);   // колір рамки
                }
                catch { }
            };
        }
    }
}
