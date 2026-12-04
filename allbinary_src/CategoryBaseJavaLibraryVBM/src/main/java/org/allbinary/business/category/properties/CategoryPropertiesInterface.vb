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

    Public Interface CategoryPropertiesInterface
        Inherits TableMappingInterface, ValidationInterface
        Overloads Sub setValue(ByVal value As String)
        Overloads Function getValue() As String
        Overloads Function getWebAppPath() As AbPath
        Overloads Function getPath(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface) As AbPath
        Overloads Function getFileName() As String
        Overloads Function isRoot() As Boolean
        Overloads Function isRealRoot() As Boolean
    End Interface

End Namespace

