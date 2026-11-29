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

    Public Class TransactionTypeFactory
        Public f_SALE As TransactionType
        Public f_CREDIT As TransactionType
        Public f_AUTHORIZATION As TransactionType
        Public f_DELAYEDCAPTURE As TransactionType
        Public f_VOID As TransactionType
        Public f_INQUIRY As TransactionType
        Public Shared f_instance As TransactionTypeFactory

        Shared Sub New()
            TransactionTypeFactory.f_instance = New TransactionTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_TransactionTypeFactory()
        End Sub

        Private Sub jfields_TransactionTypeFactory()
            Me.f_SALE = New TransactionType("Sale")
            Me.f_CREDIT = New TransactionType("Credit")
            Me.f_AUTHORIZATION = New TransactionType("Authorization")
            Me.f_DELAYEDCAPTURE = New TransactionType("Delayed Capture")
            Me.f_VOID = New TransactionType("Void")
            Me.f_INQUIRY = New TransactionType("Inquiry")
        End Sub
    

        Public Shared Overloads Function getInstance() As TransactionTypeFactory
        Return TransactionTypeFactory.f_instance
        End Function
    End Class

End Namespace

