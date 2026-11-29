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

    Public Interface AbeClientInformationInterface
        Overloads Sub init()
        Overloads Function getOperatingSystemInterface() As GenericOperatingSystem
        Overloads Function getName() As String
        Overloads Function getSpecialName() As String
        Overloads Function getVersion() As String
        Overloads Function getLicenseId() As String
        Overloads Function getLicenseServers() As BasicArrayList
        Overloads Function getLicenseServer(ByVal index As Integer) As String
        Overloads Function getNumberOfLicenseServers() As Integer
        Overloads Function toHashtable() As ABHashtable
        Overloads Function isSameId(ByVal alicenseId As String) As Boolean
        Overloads Function isLargerOrDifferentServerList(ByVal vector As BasicArrayList) As Boolean
        Overloads Function isHardSale() As Boolean
        Overloads Function toShortString() As String
    End Interface

End Namespace

