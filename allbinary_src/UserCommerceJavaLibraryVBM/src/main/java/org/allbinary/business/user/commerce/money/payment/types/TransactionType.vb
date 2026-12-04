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

    Public Class TransactionType
        Public f_name As String
    

        Public Sub New(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function isEqual(ByVal transactionType_ As TransactionType) As Boolean
        If JString.compareTo(JR.toString(Me), JR.toString(transactionType_)) = 0 Then
        Return True
        Else
        Return False
        End If
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

