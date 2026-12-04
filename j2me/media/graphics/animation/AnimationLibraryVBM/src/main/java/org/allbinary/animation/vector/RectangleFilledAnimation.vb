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

    Public Class RectangleFilledAnimation
        Inherits Animation
        Implements ColorCompositeInterface
        Public f_widthP As Integer
        Public f_heightP As Integer
    

        Public Sub New(ByVal width As Integer, ByVal height As Integer, ByVal basicColor_ As BasicColor)
        Me.f_widthP = width
        Me.f_heightP = height
        Me.setBasicColorP(basicColor_)
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
        graphics_.fillRect(x, y, Me.f_widthP, Me.f_heightP)
        End Sub
    

        Public Overridable Overloads Sub setWidth(ByVal width As Integer)
        Me.f_widthP = width
        End Sub
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        Me.f_heightP = height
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

        Private Sub jimpl_BasicColorCompositeSetterInterface_setBasicColorP_1(ByVal jp0 As BasicColor) Implements BasicColorCompositeSetterInterface.setBasicColorP
            Me.setBasicColorP(jp0)
        End Sub
    End Class

End Namespace

