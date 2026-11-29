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

    Public Class RectangleAdjustedAnimation
        Inherits Animation
        Implements ColorCompositeInterface
        Public f_width As Integer
        Public f_height As Integer
        Public f_offsetX As Integer
        Public f_offsetY As Integer
    

        Public Sub New(ByVal width As Integer, ByVal height As Integer, ByVal offsetX As Integer, ByVal offsetY As Integer, ByVal basicColor As BasicColor)
        Me.f_width = width
        Me.f_height = height
        Me.f_offsetX = offsetX
        Me.f_offsetY = offsetY
        Me.setBasicColorP(basicColor)
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_basicSetColorUtil.setBasicColorP3(graphics, Me.getBasicColorP(), Me.getColor())
        graphics.drawRect(x + Me.f_offsetX, y + Me.f_offsetY, Me.f_width, Me.f_height)
        End Sub
    

        Public Overridable Overloads Sub setWidth(ByVal width As Integer)
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Sub setOffsetX(ByVal offsetX As Integer)
        Me.f_offsetX = offsetX
        End Sub
    

        Public Overridable Overloads Sub setOffsetY(ByVal offsetY As Integer)
        Me.f_offsetY = offsetY
        End Sub
    

        Public Overloads Overrides Function getBasicColorP() As BasicColor
        Return MyBase.getBasicColorP()
        End Function
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor As BasicColor)
        MyBase.setBasicColorP(basicColor)
        End Sub

        Private Function jimpl_ColorCompositeInterface_getBasicColorP_1() As BasicColor Implements ColorCompositeInterface.getBasicColorP
            Return Me.getBasicColorP()
        End Function

        Private Sub jimpl_BasicColorCompositeSetterInterface_setBasicColorP_1(ByVal jp0 As BasicColor) Implements BasicColorCompositeSetterInterface.setBasicColorP
            Me.setBasicColorP(jp0)
        End Sub
    End Class

End Namespace

