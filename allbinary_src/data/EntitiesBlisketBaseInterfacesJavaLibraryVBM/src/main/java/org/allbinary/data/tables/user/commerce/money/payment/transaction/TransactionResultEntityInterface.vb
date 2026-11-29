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

    Public Interface TransactionResultEntityInterface
        Inherits BasicDataTableInterface
        Overloads Function getTransactionResultInterface(ByVal orderNumber As String) As TransactionResultInterface
        Overloads Sub remove(ByVal userName As String, ByVal orderNumber As String)
        Overloads Sub add(ByVal userName As String, ByVal orderNumber As String, ByVal resultInterface As TransactionResultInterface)
    End Interface

End Namespace

