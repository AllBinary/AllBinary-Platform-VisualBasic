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

    Public Class BasicGameDemoPaintable
        Inherits StatePaintable
        Public f_mainDemoStatePaintable As Paintable
        Public f_ownershipPaintable As Paintable
        Public f_helpPaintableInterface As Paintable
        Public f_currentStatePaintable As Paintable

        Private Sub jfields_BasicGameDemoPaintable()
            Me.f_currentStatePaintable = NullPaintable.getInstance()
        End Sub
    

        Public Sub New(ByVal mainDemoStatePaintable As Paintable, ByVal ownershipPaintable As Paintable, ByVal helpPaintableInterface As Paintable)
            Me.jfields_BasicGameDemoPaintable()
        Me.f_mainDemoStatePaintable = mainDemoStatePaintable
        Me.setCurrentStatePaintable(NullPaintable.getInstance())
        Me.f_ownershipPaintable = ownershipPaintable
        Me.f_helpPaintableInterface = helpPaintableInterface
        End Sub
    

        Public Overloads Overrides Sub setState(ByVal state As Integer)
        If state = 0 Then
            Me.setCurrentStatePaintable(Me.getMainDemoStatePaintable())
        ElseIf state = 1 Then
            Me.setCurrentStatePaintable(Me.f_helpPaintableInterface)
        Else
            Me.setCurrentStatePaintable(Me.f_ownershipPaintable)
        End If
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.getCurrentStatePaintable().paint(graphics_)
        End Sub
    

        Public Overridable Overloads Function getHelpPaintableInterface() As Paintable
        Return Me.f_helpPaintableInterface
        End Function
    

        Public Overridable Overloads Sub setCurrentStatePaintable(ByVal currentStatePaintable As Paintable)
        Me.f_currentStatePaintable = currentStatePaintable
        End Sub
    

        Public Overridable Overloads Function getCurrentStatePaintable() As Paintable
        Return Me.f_currentStatePaintable
        End Function
    

        Public Overridable Overloads Function getMainDemoStatePaintable() As Paintable
        Return Me.f_mainDemoStatePaintable
        End Function
    End Class

End Namespace

