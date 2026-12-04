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

    Public Class ColorFillBasePaintable
        Inherits Paintable
        Implements ColorCompositeInterface
        Public f_basicColor As BasicColor
        Public f_colorP As Integer

        Private Sub jfields_ColorFillBasePaintable()
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
        End Sub
    

        Public Sub New(ByVal basicColor_ As BasicColor)
            Me.jfields_ColorFillBasePaintable()
        Me.setBasicColorP(basicColor_)
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        Me.setColor(Me.getBasicColorP().intValue())
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function
    

        Public Overridable Overloads Function getColor() As Integer
        Return Me.f_colorP
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal color As Integer)
        Me.f_colorP = color
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub

        Private Function jimpl_ColorCompositeInterface_getBasicColorP_1() As BasicColor Implements ColorCompositeInterface.getBasicColorP
            Return Me.getBasicColorP()
        End Function

        Private Sub jimpl_BasicColorCompositeSetterInterface_setBasicColorP_1(ByVal jp0 As BasicColor) Implements BasicColorCompositeSetterInterface.setBasicColorP
            Me.setBasicColorP(jp0)
        End Sub
    End Class

End Namespace

