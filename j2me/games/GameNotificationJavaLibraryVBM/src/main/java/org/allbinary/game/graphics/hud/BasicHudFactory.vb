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

    Public Class BasicHudFactory
        Public f_DIRECTION_EXCEPTION As String
        Public f_VERTICAL As Integer
        Public f_HORIZONTAL As Integer
        Public f_BOTTOMLEFT As Integer
        Public f_BOTTOMRIGHT As Integer
        Public f_TOPLEFT As Integer
        Public f_TOPRIGHT As Integer
        Public f_BOTTOMCENTER As Integer
        Public f_TOPCENTER As Integer
        Public f_ABSOLUTE As Integer
        Public Shared f_instance As BasicHudFactory

        Shared Sub New()
            BasicHudFactory.f_instance = New BasicHudFactory()
        End Sub

        Private Sub jfields_BasicHudFactory()
            Me.f_DIRECTION_EXCEPTION = "Only Horizontal Direction is Allowed Currently"
            Me.f_VERTICAL = 0
            Me.f_HORIZONTAL = 1
            Me.f_BOTTOMLEFT = 0
            Me.f_BOTTOMRIGHT = 1
            Me.f_TOPLEFT = 2
            Me.f_TOPRIGHT = 3
            Me.f_BOTTOMCENTER = 4
            Me.f_TOPCENTER = 5
            Me.f_ABSOLUTE = 6
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicHudFactory
        Return BasicHudFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_BasicHudFactory()
        End Sub
    End Class

End Namespace

