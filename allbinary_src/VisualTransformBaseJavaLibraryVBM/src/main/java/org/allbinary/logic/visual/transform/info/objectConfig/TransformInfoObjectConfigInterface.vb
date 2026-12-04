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

    Public Interface TransformInfoObjectConfigInterface
        Inherits DomDocumentMappingInterface
        Overloads Function containsView(ByVal transformInfoInterface_ As TransformInfoInterface) As Boolean
        Overloads Function getName() As String
        Overloads Function getTransformsGroup(ByVal group As String) As BasicArrayList
        Overloads Function getTransforms() As BasicArrayList
        Overloads Function getParentTransforms() As BasicArrayList
        Overloads Function getGroupTransforms() As BasicArrayList
        Overloads Function getOutputTypeName() As String
        Overloads Sub setOutputTypeName(ByVal value As String)
        Overloads Function getInputOutputTypeName() As String
        Overloads Function getInputOutputTypeFile() As String
        Overloads Function getImportUriPath() As String
    End Interface

End Namespace

