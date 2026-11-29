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

    Public Interface AbeLicenseInterface
        Overloads Function hasKey() As Boolean
        Overloads Function getKey(ByVal keyName As String) As String
        Overloads Function getLicenseId() As String
        Overloads Function getServers() As BasicArrayList
        Overloads Function getSpecial() As String
        Overloads Function getLicenseType() As LicenseType
        Overloads Function isValid() As Boolean
    End Interface

End Namespace

