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

    Public Interface StreetAddressesEntityInterface
        Inherits BasicDataTableInterface
        Overloads Sub remove(ByVal index As Object)
        Overloads Sub add(ByVal address As StreetAddress)
        Overloads Sub update(ByVal address As StreetAddress)
        Overloads Function getLastId() As String
        Overloads Function getDefault() As StreetAddress
        Overloads Sub setDefault(ByVal value As String)
    End Interface

End Namespace

