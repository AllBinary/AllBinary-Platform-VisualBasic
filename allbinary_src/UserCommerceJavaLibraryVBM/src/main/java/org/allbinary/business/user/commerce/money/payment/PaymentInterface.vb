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

    Public Interface PaymentInterface
        Overloads Sub setName(ByVal value As String)
        Overloads Sub setType(ByVal value As String)
        Overloads Sub setExpiration(ByVal value As String)
        Overloads Sub setNumber(ByVal value As String)
        Overloads Function getId() As String
        Overloads Function getName() As String
        Overloads Function [getType]() As String
        Overloads Function getExpiration() As String
        Overloads Function getEncryption() As String
        Overloads Function getNumber() As String
        Overloads Function getLastFour() As String
        Overloads Function isDefault() As Boolean
    End Interface

End Namespace

