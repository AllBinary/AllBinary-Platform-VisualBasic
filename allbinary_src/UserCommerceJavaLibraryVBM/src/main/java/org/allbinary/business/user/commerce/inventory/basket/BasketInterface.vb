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

    Public Interface BasketInterface
        Overloads Sub addItem(ByVal id_ As String, ByVal num As String)
        Overloads Sub removeItem(ByVal id_ As String)
        Overloads Sub adjustItem(ByVal id_ As String, ByVal num As String)
        Overloads Function getTotalWeight() As String
        Overloads Function getNumberOfItems() As Object
        Overloads Function getIds() As [Set]
        Overloads Function getItems() As HashMap
        Overloads Function getNumberOf(ByVal product As String) As Object
        Overloads Function getSubTotal() As Money
    End Interface

End Namespace

