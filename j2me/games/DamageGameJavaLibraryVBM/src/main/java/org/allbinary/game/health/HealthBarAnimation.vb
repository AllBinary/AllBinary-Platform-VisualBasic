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

    Public Class HealthBarAnimation
        Inherits Animation
        Public f_basicColorFactory As BasicColorFactory
        Public f_x2 As Integer
        Public f_thickness As Integer
        Public f_location As Integer
        Public f_allbinaryLayer As AllBinaryLayer

        Private Sub jfields_HealthBarAnimation()
            Me.f_basicColorFactory = BasicColorFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer, ByVal location As Integer)
            Me.jfields_HealthBarAnimation()
        Me.f_allbinaryLayer = layerInterface_
        Me.f_location = location
        Dim basicHudFactory_ As BasicHudFactory = BasicHudFactory.getInstance()
        If (Me.f_location <> basicHudFactory_.f_TOPLEFT) AndAlso (Me.f_location <> basicHudFactory_.f_BOTTOMLEFT) Then
            Throw JR.toThrow(New JException("Location Not Valid"))
        End If
        If layerInterface_.getWidth() > 40 Then
            Me.f_thickness = 3
        ElseIf layerInterface_.getWidth() > 20 Then
            Me.f_thickness = 2
        Else
            Me.f_thickness = 1
        End If
        End Sub
    

        Public Overridable Overloads Sub onHealthChange(ByVal newX2 As Integer)
        Me.f_x2 = newX2
        Dim quarter As Integer = (Me.f_allbinaryLayer.getWidth() >> 2)
        If Me.f_x2 > (quarter * 3) Then
            Me.f_basicColor = Me.f_basicColorFactory.f_GREEN
            Me.f_colorP = Me.f_basicColor.intValue()
        ElseIf Me.f_x2 > (quarter * 2) Then
            Me.f_basicColor = Me.f_basicColorFactory.f_YELLOW
            Me.f_colorP = Me.f_basicColor.intValue()
        ElseIf Me.f_x2 > quarter Then
            Me.f_basicColor = Me.f_basicColorFactory.f_ORANGE
            Me.f_colorP = Me.f_basicColor.intValue()
        Else
            Me.f_basicColor = Me.f_basicColorFactory.f_RED
            Me.f_colorP = Me.f_basicColor.intValue()
        End If
        End Sub
    

        Public Overridable Overloads Function getY() As Integer
        Dim basicHudFactory_ As BasicHudFactory = BasicHudFactory.getInstance()
        If Me.f_location = basicHudFactory_.f_TOPLEFT Then
            Return Me.f_allbinaryLayer.getViewPosition().getY() - 4
        ElseIf Me.f_location = basicHudFactory_.f_BOTTOMLEFT Then
            Return Me.f_allbinaryLayer.getViewPosition().getY2() + 4
        End If
        Return -1
        End Function
    End Class

End Namespace

