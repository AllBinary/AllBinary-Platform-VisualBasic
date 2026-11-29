' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class PlayerStateUtil
        Public f_commonStrings As CommonStrings
        Public f_UNREALIZED As String
        Public f_REALIZED As String
        Public f_PREFETCHED As String
        Public f_STARTED As String
        Public f_CLOSED As String
        Public Shared f_instance As PlayerStateUtil

        Shared Sub New()
            PlayerStateUtil.f_instance = New PlayerStateUtil()
        End Sub

        Public Sub New()
            Me.jfields_PlayerStateUtil()
        End Sub

        Private Sub jfields_PlayerStateUtil()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_UNREALIZED = "UNREALIZED"
            Me.f_REALIZED = "REALIZED"
            Me.f_PREFETCHED = "PREFETCHED"
            Me.f_STARTED = "STARTED"
            Me.f_CLOSED = "CLOSED"
        End Sub
    

        Public Shared Overloads Function getInstance() As PlayerStateUtil
        Return PlayerStateUtil.f_instance
        End Function
    

        Public Overridable Overloads Function convert(ByVal state As Integer) As String
        If state = Player.JStatic.f_UNREALIZED Then
            Return Me.f_UNREALIZED
        ElseIf state = Player.JStatic.f_REALIZED Then
            Return Me.f_REALIZED
        ElseIf state = Player.JStatic.f_PREFETCHED Then
            Return Me.f_PREFETCHED
        ElseIf state = Player.JStatic.f_STARTED Then
            Return Me.f_STARTED
        ElseIf state = Player.JStatic.f_CLOSED Then
            Return Me.f_CLOSED
        End If
        Return Me.f_commonStrings.f_UNKNOWN
        End Function
    End Class

End Namespace

