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

    Public Class GamePerformanceInitUpdatePaintable
        Inherits InitUpdatePaintable
        Implements UpdateMyFontInterface
        Public f_halfHeight As Integer
        Public f_yArray As Integer()
        Public f_myFontProcessor As MyFontProcessor
        Public f_baseRefreshHelperCharArray As Char()()
        Public f_defaultStringWidth As Integer
        Public f_RED As Integer

        Public Sub New()
            Me.jfields_GamePerformanceInitUpdatePaintable()
        End Sub

        Private Sub jfields_GamePerformanceInitUpdatePaintable()
            Me.f_halfHeight = DisplayInfoSingleton.getInstance().getLastHalfHeight()
            Me.f_yArray = New Integer() {Me.f_halfHeight + 30, Me.f_halfHeight + 30, (Me.f_halfHeight + 30) + 15, (Me.f_halfHeight + 30) + 15, (Me.f_halfHeight + 30) + 30, (Me.f_halfHeight + 30) + 30, (Me.f_halfHeight + 30) + 45, (Me.f_halfHeight + 30) + 45}
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_baseRefreshHelperCharArray = JR.newArray2(Of Char)(0, 0)
            Me.f_RED = BasicColorFactory.getInstance().f_RED.intValue()
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_defaultStringWidth = MyFontProcessor.defaultStringWidth(font_, 2)
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub init()
        End Sub
    

        Public Overloads Overrides Sub update()
        Me.f_baseRefreshHelperCharArray = GameStatisticsFactory.getInstance().to2DCharArray()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_myFontProcessor.process(graphics_)
        graphics_.setColor(Me.f_RED)
        Dim charArray As Char() = Nothing
        Dim charArray2 As Char() = Nothing
        Dim size2 As Integer = 0
        Dim size3 As Integer = 0
        Dim size As Integer = Me.f_baseRefreshHelperCharArray.Length - 2
        If True Then
        Dim index As Integer = size
        Do While index >= 0
            charArray = Me.f_baseRefreshHelperCharArray(index)
            charArray2 = Me.f_baseRefreshHelperCharArray(index + 1)
            size2 = charArray.Length
            size3 = charArray2.Length
            graphics_.drawChars(charArray, 0, size2, 0, Me.f_yArray(index), 0)
            graphics_.drawChars(charArray2, 0, size3, size2 * Me.f_defaultStringWidth, Me.f_yArray(index + 1), 0)
        jcontinue1:
            index = index - 2
        Loop
        End If
        jbreak1:
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

