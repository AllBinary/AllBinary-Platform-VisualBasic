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

    Public Interface AdvertisementAreasEntityInterface
        Inherits BasicDataTableInterface
        Overloads Function [get](ByVal storeName As String) As BasicArrayList
        Overloads Function [get](ByVal storeName As String, ByVal advertisementAreaName As String) As AdvertisementAreaInterface
        Overloads Sub delete(ByVal value As String)
        Overloads Sub insert(ByVal values As BasicArrayList)
        Overloads Sub update(ByVal updatedValues As HashMap)
    End Interface

End Namespace

