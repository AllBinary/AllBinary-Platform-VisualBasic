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

    Public Class QuoteRequestData
        Public f_ID As String
        Public f_PROJECT_INFO As String
        Public f_CUSTOMER_COMMENTS As String
        Public f_BUDGET As String
        Public f_TIMEFRAME As String
        Public f_COMMENTS As String
        Public Shared f_instance As QuoteRequestData

        Shared Sub New()
            QuoteRequestData.f_instance = New QuoteRequestData()
        End Sub

        Private Sub jfields_QuoteRequestData()
            Me.f_ID = "QUOTEREQUEST_ID"
            Me.f_PROJECT_INFO = "QUOTEREQUEST_PROJECT_INFO"
            Me.f_CUSTOMER_COMMENTS = "QUOTEREQUEST_CUSTOMER_COMMENTS"
            Me.f_BUDGET = "QUOTEREQUEST_BUDGET"
            Me.f_TIMEFRAME = "QUOTEREQUEST_TIMEFRAME"
            Me.f_COMMENTS = "QUOTEREQUEST_COMMENTS"
        End Sub
    

        Public Shared Overloads Function getInstance() As QuoteRequestData
        Return QuoteRequestData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_QuoteRequestData()
        End Sub
    End Class

End Namespace

