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

    Public Interface TransformInfoEntityInterface
        Inherits BasicDataTableInterface
        Overloads Function [get](ByVal name As String, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As TransformInfoInterface
        Overloads Function getObjectConfigs(ByVal storeName As String) As BasicArrayList
        Overloads Function getNames(ByVal storeName As String) As BasicArrayList
        Overloads Sub delete(ByVal name As String)
        Overloads Sub insert(ByVal values As BasicArrayList)
        Overloads Sub update(ByVal updatedValues As HashMap)
    End Interface

End Namespace

