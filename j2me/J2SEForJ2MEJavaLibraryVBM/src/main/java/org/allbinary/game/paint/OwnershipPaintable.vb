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

    Public Class OwnershipPaintable
        Inherits Paintable
        Implements UpdateMyFontInterface
        Public f_logUtil As LogUtil
        Public f_displayInfo As DisplayInfoSingleton
        Public f_myFontProcessor As MyFontProcessor
        Public f_COPYRIGHT As String
        Public f_basicColor As BasicColor
        Public f_color As Integer
        Public f_anchor As Integer
        Public f_COPYRIGHT_Y As Integer
        Public f_beginWidth As Integer

        Private Sub jfields_OwnershipPaintable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_displayInfo = DisplayInfoSingleton.getInstance()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_COPYRIGHT = "AllBinary Copyright (c) 2011"
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
            Me.f_color = Me.f_basicColor.intValue()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Shared Overloads Function getInstance() As OwnershipPaintable
        Return New OwnershipPaintable()
        End Function
    

        Public Sub New()
            Me.jfields_OwnershipPaintable()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_COPYRIGHT_Y = 2 * font_.getHeight()
        Me.f_beginWidth = (font_.stringWidth(Me.f_COPYRIGHT) >> 1)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        Me.f_color = basicColor_.intValue()
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        graphics_.setColor(Me.f_color)
        Dim halfWidth As Integer = Me.f_displayInfo.getLastHalfWidth()
        Dim height As Integer = Me.f_displayInfo.getLastHeight()
        graphics_.drawString(Me.f_COPYRIGHT, halfWidth - Me.f_beginWidth, height - Me.f_COPYRIGHT_Y, Me.f_anchor)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

