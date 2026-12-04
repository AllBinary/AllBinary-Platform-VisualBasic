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

    Public Interface TransformInfoInterface
        Inherits TableMappingInterface
        Overloads Function log() As String
        Overloads Sub override(ByVal hashMap As HashMap)
        Overloads Function getName() As String
        Overloads Sub setStoreName(ByVal value As String)
        Overloads Function getStoreName() As String
        Overloads Function getObjectFile() As String
        Overloads Function getObject() As Object
        Overloads Function getTemplateFilePath() As AbPath
        Overloads Function getTemplateFile() As String
        Overloads Function getTemplate() As String
        Overloads Function getDataFilePath() As AbPath
        Overloads Function getDataFile() As String
        Overloads Function getDataDocument() As Document
        Overloads Sub setName(ByVal value As String)
        Overloads Sub setObjectFile(ByVal value As String)
        Overloads Sub setObject(ByVal anyType As Object)
        Overloads Sub setObjectConfigInterface(ByVal transformInfoObjectConfigInterface_ As TransformInfoObjectConfigInterface)
        Overloads Function getObjectConfigInterface() As TransformInfoObjectConfigInterface
        Overloads Sub setTemplateFile(ByVal value As String)
        Overloads Sub setTemplate(ByVal value As String)
        Overloads Sub setDataFile(ByVal value As String)
        Overloads Sub setData(ByVal value As String)
        Overloads Sub setChild()
        Overloads Function isChild() As Boolean
    End Interface

End Namespace

