' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class SimpleTextPaintable
        Inherits Paintable
        Implements UpdateMyFontInterface
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_text As String
        Public f_basicColor As BasicColor
        Public f_topScoresWidth As Integer
        Public f_fontHeight As Integer
        Public f_anchor As Integer

        Private Sub jfields_SimpleTextPaintable()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_topScoresWidth = 0
            Me.f_fontHeight = 0
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal text As String, ByVal basicColor As BasicColor)
            Me.jfields_SimpleTextPaintable()
        Me.f_text = text
        Me.f_basicColor = basicColor
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics As Graphics)
        Dim font As Font = graphics.getFont()
        Me.f_topScoresWidth = (font.stringWidth(Me.f_text) >> 1)
        Me.f_fontHeight = font.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics As Graphics)
        Me.f_myFontProcessor.process(graphics)
        Dim width As Integer = Me.f_displayInfoSingleton.getLast()(Me.f_displayInfoSingleton.f_WIDTH)
        graphics.setColor(Me.getBasicColorP().intValue())
        graphics.drawString(Me.f_text, (width >> 1) - Me.f_topScoresWidth, Me.f_fontHeight, Me.f_anchor)
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor As BasicColor)
        Me.f_basicColor = basicColor
        End Sub
    

        Public Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        Me.f_text = text
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Function getText() As String
        Return Me.f_text
        End Function

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

