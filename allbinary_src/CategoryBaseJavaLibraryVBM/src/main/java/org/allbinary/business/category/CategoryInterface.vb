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

    Public Interface CategoryInterface
        Inherits TableMappingInterface, ValidationInterface
        Overloads Function getChildNodes() As BasicArrayList
        Overloads Function addChildProperty(ByVal categoryPropertiesInterface_ As CategoryPropertiesInterface) As Boolean
        Overloads Function addChild(ByVal categoryInterface_ As CategoryInterface) As Boolean
        Overloads Function removeChild(ByVal categoryInterface_ As CategoryInterface) As Boolean
        Overloads Function isLeaf() As Boolean
        Overloads Function getProperties() As CategoryPropertiesInterface
        Overloads Sub setProperties(ByVal categoryPropertiesInterface_ As CategoryPropertiesInterface)
        Overloads Function getHierarchy() As CategoryHierarchyInterface
        Overloads Sub setHierarchy(ByVal categoryHierarchyInterface_ As CategoryHierarchyInterface)
        Overloads Function getPath() As AbPath
        Overloads Function getFilePath() As AbPath
        Overloads Function getWebAppPath() As AbPath
        Overloads Function getRootFilePath() As AbPath
        Overloads Sub log()
    End Interface

End Namespace

