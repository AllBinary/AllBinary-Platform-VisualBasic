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

    Public Class AdjustedCircleAnimation
        Inherits CircleAnimation
        Public f_xAdjustment As Integer
        Public f_yAdjustment As Integer
    

        Public Shared Overloads Function createAnimation(ByVal width As Integer, ByVal height As Integer, ByVal xAdjustment As Integer, ByVal yAdjustment As Integer, ByVal basicColor As BasicColor) As AdjustedCircleAnimation
        Dim adjustedCircleAnimation As AdjustedCircleAnimation = New AdjustedCircleAnimation(width, height, basicColor)
        adjustedCircleAnimation.initXY(xAdjustment, yAdjustment)
        Return adjustedCircleAnimation
        End Function
    

        Public Shared Overloads Function createW(ByVal width As Integer, ByVal height As Integer, ByVal innerWidth As Integer, ByVal basicColor As BasicColor) As AdjustedCircleAnimation
        Dim adjustedCircleAnimation As AdjustedCircleAnimation = New AdjustedCircleAnimation(width, height, basicColor)
        adjustedCircleAnimation.init(innerWidth)
        Return adjustedCircleAnimation
        End Function
    

        Public Sub New(ByVal width As Integer, ByVal height As Integer, ByVal basicColor As BasicColor)
            MyBase.New(width, height, basicColor)
        
        End Sub
    

        Public Overloads Sub initXY(ByVal xAdjustment As Integer, ByVal yAdjustment As Integer)
        Me.f_xAdjustment = xAdjustment
        Me.f_yAdjustment = yAdjustment
        End Sub
    

        Public Overloads Sub init(ByVal innerWidth As Integer)
        If AndroidUtil.isAndroid() Then
            Dim widthPortion As Integer = (((innerWidth \ 3) * 10) \ 7)
            Me.f_xAdjustment = -(((Me.f_width >> 1) - widthPortion))
            Me.f_yAdjustment = Me.f_xAdjustment
        Else
            Me.f_xAdjustment = -(((Me.f_width >> 1) - innerWidth))
            Me.f_yAdjustment = Me.f_xAdjustment
        End If
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_basicSetColorUtil.setBasicColorP3(graphics, Me.getBasicColorP(), Me.getColor())
        graphics.drawArc(x + Me.f_xAdjustment, y + Me.f_yAdjustment, Me.f_width, Me.f_height, 0, Me.f_TOTAL_ANGLE)
        End Sub
    End Class

End Namespace

