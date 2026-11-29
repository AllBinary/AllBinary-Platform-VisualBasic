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

    Public Class StoreFrontsData
        Public f_TYPE As String
        Public f_RETAIL As String
        Public f_SUBSCRIPTION As String
        Public f_AUCTION As String
        Public f_NEWS As String
        Public f_BLOG As String
        Public f_FORUM As String
        Public Shared f_instance As StoreFrontsData

        Shared Sub New()
            StoreFrontsData.f_instance = New StoreFrontsData()
        End Sub

        Public Sub New()
            Me.jfields_StoreFrontsData()
        End Sub

        Private Sub jfields_StoreFrontsData()
            Me.f_TYPE = "STOREFRONTS_TYPE"
            Me.f_RETAIL = "STOREFRONTS_RETAIL"
            Me.f_SUBSCRIPTION = "STOREFRONTS_SUBSCRIPTION"
            Me.f_AUCTION = "STOREFRONTS_AUCTION"
            Me.f_NEWS = "STOREFRONTS_NEWS"
            Me.f_BLOG = "STOREFRONTS_BLOG"
            Me.f_FORUM = "STOREFRONTS_FORUM"
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreFrontsData
        Return StoreFrontsData.f_instance
        End Function
    End Class

End Namespace

