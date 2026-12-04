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

    Public Class LineAnimation
        Inherits Animation
        Implements ColorCompositeInterface, PositionInterface
        Public f_newLine As Integer()()
        Public f_tempLine As Integer()()
        Public f_line As Integer()()

        Private Sub jfields_LineAnimation()
            Me.f_newLine = JR.newArray2(Of Integer)(2, 2)
            Me.f_tempLine = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY
            Me.f_line = JR.newArray2(Of Integer)(2, 2)
        End Sub
    

        Public Sub New(ByVal basicColor_ As BasicColor)
            Me.jfields_LineAnimation()
        Me.setBasicColorP(basicColor_)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal x As Integer, ByVal y As Integer)
        Me.f_newLine(0)(0) = x
        Me.f_newLine(0)(1) = y
        Me.f_newLine(1)(0) = x
        Me.f_newLine(1)(1) = y
        Me.f_tempLine = Me.f_line
        Me.f_line = Me.f_newLine
        Me.f_newLine = Me.f_tempLine
        End Sub
    

        Public Overridable Overloads Sub setPosition(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_newLine(0)(0) = Me.f_line(1)(0)
        Me.f_newLine(0)(1) = Me.f_line(1)(1)
        Me.f_newLine(1)(0) = x
        Me.f_newLine(1)(1) = y
        Me.f_tempLine = Me.f_line
        Me.f_line = Me.f_newLine
        Me.f_newLine = Me.f_tempLine
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Dim currentLine As Integer()() = Me.f_line
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
        graphics_.drawLine(currentLine(0)(0), currentLine(0)(1), currentLine(1)(0), currentLine(1)(1))
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Function getBasicColorP() As BasicColor
        Return MyBase.getBasicColorP()
        End Function
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        MyBase.setBasicColorP(basicColor_)
        End Sub

        Private Function jimpl_ColorCompositeInterface_getBasicColorP_1() As BasicColor Implements ColorCompositeInterface.getBasicColorP
            Return Me.getBasicColorP()
        End Function

        Private Sub jimpl_PositionInterface_setPosition_1(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements PositionInterface.setPosition
            Me.setPosition(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_BasicColorCompositeSetterInterface_setBasicColorP_1(ByVal jp0 As BasicColor) Implements BasicColorCompositeSetterInterface.setBasicColorP
            Me.setBasicColorP(jp0)
        End Sub
    End Class

End Namespace

