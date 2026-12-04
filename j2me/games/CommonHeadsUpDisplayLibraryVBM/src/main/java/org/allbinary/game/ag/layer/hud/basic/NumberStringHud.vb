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

    Public Class NumberStringHud
        Inherits BasicHud
        Implements PaintableInterface
        Public f_primitiveLongUtil As PrimitiveLongUtil
        Public f_prependString As String
        Public f_PREPEND_STRING As Char()
        Public f_value As Integer
        Public f_max As Integer
        Public f_offset As Integer
        Public f_valueString As Char()
        Public f_valueTotalDigits As Integer
    

        Public Sub New(ByVal prependString As String, ByVal max As Integer, ByVal location As Integer, ByVal direction As Integer, ByVal bufferZone As Integer, ByVal basicColor_ As BasicColor)
            MyBase.New(location, direction, bufferZone, basicColor_)
        
        Me.f_prependString = prependString
        Me.f_PREPEND_STRING = JString.toCharArray(prependString)
        Me.f_valueString = PrimitiveLongSingleton.getInstance().f_NUMBER_CHAR_ARRAYS(0)
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(max + 1)
        Me.f_max = max
        Me.f_value = 0
        If direction = 0 Then
            Throw JR.toThrow(New JRuntimeException(BasicHudFactory.getInstance().f_DIRECTION_EXCEPTION))
        End If
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_offset = font_.stringWidth(Me.f_prependString) + MyFontProcessor.defaultCharWidth(font_)
        MyBase.updateMeasurement(graphics_)
        End Sub
    

        Public Overridable Overloads Function [get]() As Integer
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Sub add(ByVal value As Integer)
        Me.[set](Me.f_value + value)
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal value As Integer)
        Me.f_value = value
        If Me.f_value > Me.f_max Then
            Me.f_value = 0
        End If
        Me.f_valueString = Me.f_primitiveLongUtil.getCharArray(Me.f_value)
        Me.f_valueTotalDigits = Me.f_primitiveLongUtil.getCurrentTotalDigits()
        End Sub
    

        Public Overridable Overloads Sub reduce(ByVal value As Integer)
        Me.[set](Me.f_value - value)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        MyBase.paintDX(graphics_, Me.f_PREPEND_STRING, 0, Me.f_PREPEND_STRING.Length, Me.f_valueString, 0, Me.f_valueTotalDigits, Me.f_offset)
        End Sub
    

        Public Overridable Overloads Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Dim charArray As Char() = Me.f_PREPEND_STRING
        Dim len As Integer = Me.f_PREPEND_STRING.Length
        Dim charArray2 As Char() = Me.f_valueString
        Dim len2 As Integer = Me.f_valueTotalDigits
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.getBasicColorP())
        graphics_.drawChars(charArray, 0, len, x, y, 0)
        graphics_.drawChars(charArray2, 0, len2, x - Me.f_offset, y, 0)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub
    End Class

End Namespace

