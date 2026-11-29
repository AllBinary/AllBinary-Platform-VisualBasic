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

    Public Class CachePolicyFactory
        Public f_NAME As String
        Public f_MAX_TIME_THOUSAND_MAX As CachePolicy
        Public f_THIRTY_MINUTES_TEN_THOUSAND_MAX As CachePolicy
        Public f_THIRTY_MINUTES_FIFTY_THOUSAND_MAX As CachePolicy
        Public f_ONE_MINUTE_FIVE_MAX As CachePolicy
        Public f_ONE_MINUTE_TEN_MAX As CachePolicy
        Public f_ONE_MINUTE_ONE_HUNDRED_MAX As CachePolicy
        Public Shared f_instance As CachePolicyFactory

        Shared Sub New()
            CachePolicyFactory.f_instance = New CachePolicyFactory()
        End Sub

        Public Sub New()
            Me.jfields_CachePolicyFactory()
        End Sub

        Private Sub jfields_CachePolicyFactory()
            Me.f_NAME = "lru"
            Me.f_MAX_TIME_THOUSAND_MAX = New CachePolicy(Me.f_NAME, JLong.f_MAX_VALUE, 1000)
            Me.f_THIRTY_MINUTES_TEN_THOUSAND_MAX = New CachePolicy(Me.f_NAME, (1000 * 60) * 30, 10000)
            Me.f_THIRTY_MINUTES_FIFTY_THOUSAND_MAX = New CachePolicy(Me.f_NAME, (1000 * 60) * 30, 100000)
            Me.f_ONE_MINUTE_FIVE_MAX = New CachePolicy(Me.f_NAME, (1000 * 60) * 1, 5)
            Me.f_ONE_MINUTE_TEN_MAX = New CachePolicy(Me.f_NAME, (1000 * 60) * 1, 10)
            Me.f_ONE_MINUTE_ONE_HUNDRED_MAX = New CachePolicy(Me.f_NAME, (1000 * 60) * 1, 100)
        End Sub
    

        Public Shared Overloads Function getInstance() As CachePolicyFactory
        Return CachePolicyFactory.f_instance
        End Function
    End Class

End Namespace

