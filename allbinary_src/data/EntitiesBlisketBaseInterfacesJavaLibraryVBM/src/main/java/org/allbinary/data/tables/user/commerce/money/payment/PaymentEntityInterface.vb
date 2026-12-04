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

    Public Interface PaymentEntityInterface
        Inherits BasicDataTableInterface
        Overloads Function getLastId(ByVal userName As String) As String
        Overloads Sub setDefault(ByVal userName As String, ByVal index As Object)
        Overloads Function getDefault(ByVal userName As String) As PaymentInterface
        Overloads Function [get](ByVal userName As String) As BasicArrayList
        Overloads Sub add(ByVal userName As String, ByVal paymentInterface_ As PaymentInterface)
        Overloads Sub remove(ByVal userName As String, ByVal index As Object)
        Overloads Sub insert(ByVal values As BasicArrayList)
    End Interface

End Namespace

