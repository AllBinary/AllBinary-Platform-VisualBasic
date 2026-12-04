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

    Public Class LevelHudWidget
        Inherits BasicHud
        Implements PaintableInterface
        Public f_level As Integer
        Public f_maxlevel As Integer
        Public f_levelString As Char()
        Public f_levelNumberCharArray As Char()
        Public f_levelNumberTotalDigits As Integer
        Public f_offset As Integer
        Public f_primitiveLongUtil As PrimitiveLongUtil

        Private Sub jfields_LevelHudWidget()
            Me.f_levelNumberCharArray = NullUtil.getInstance().f_NULL_CHAR_ARRAY
        End Sub
    

        Public Shared Overloads Function createHud(ByVal maxlevel As Integer, ByVal location As Integer, ByVal direction As Integer) As LevelHudWidget
        Return New LevelHudWidget(maxlevel, location, direction)
        End Function
    

        Public Sub New(ByVal maxlevel As Integer, ByVal location As Integer, ByVal direction As Integer)
            MyBase.New(location, direction, 2, BasicColorFactory.getInstance().f_GREY)
            Me.jfields_LevelHudWidget()
        
        Me.f_primitiveLongUtil = PrimitiveLongUtil.createPowerOfTen(1000)
        Dim LEVEL As String = "Lv "
        Me.f_levelString = JString.toCharArray(LEVEL)
        Me.f_maxlevel = maxlevel
        Me.f_level = maxlevel
        Me.update()
        Me.f_updateMaxHeight = 14
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_updateMaxWidth = font_.getSize() * 4
        Me.f_offset = font_.charsWidth(Me.f_levelString, 0, Me.f_levelString.Length) + font_.getSize()
        MyBase.updateMeasurement(graphics_)
        End Sub
    

        Public Overloads Sub update()
        Me.f_levelNumberCharArray = Me.f_primitiveLongUtil.getCharArray(Me.f_level)
        Me.f_levelNumberTotalDigits = Me.f_primitiveLongUtil.getCurrentTotalDigits()
        End Sub
    

        Public Overridable Overloads Sub setLevel(ByVal level As Integer)
        Me.f_level = level
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub nextLevel()
        Me.f_level += 1
        Me.update()
        End Sub
    

        Public Overridable Overloads Sub previousLevel()
        Me.f_level -= 1
        If Me.f_level < 0 Then
            Me.f_level = 0
        End If
        Me.update()
        End Sub
    

        Public Overridable Overloads Function isComplete() As Boolean
        If Me.f_level <= Me.f_maxlevel Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        MyBase.paintDX(graphics_, Me.f_levelString, 0, Me.f_levelString.Length, Me.f_levelNumberCharArray, 0, Me.f_levelNumberTotalDigits, Me.f_offset)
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

