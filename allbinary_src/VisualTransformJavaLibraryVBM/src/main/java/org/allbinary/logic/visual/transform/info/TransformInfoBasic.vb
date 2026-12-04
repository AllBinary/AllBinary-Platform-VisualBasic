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

    Public Class TransformInfoBasic
        Inherits AbContext
        Implements TransformInfoHttpInterface
        Public f_storeFrontInterface As StoreFrontInterface
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
        
        Me.f_storeFrontInterface = storeFrontInterface_
        End Sub
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeFrontInterface.getName()
        End Function
    

        Public Overridable Overloads Function log() As String
        Return Me.f_commonStrings.f_NOT_IMPLEMENTED
        End Function
    

        Public Overridable Overloads Sub override(ByVal hashMap As HashMap)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getObjectFile() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getObject() As Object
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getObjectConfigInterface() As TransformInfoObjectConfigInterface
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub setObjectConfigInterface(ByVal transformInfoObjectConfigInterface_ As TransformInfoObjectConfigInterface)
        End Sub
    

        Public Overridable Overloads Function getTemplateFilePath() As AbPath
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getTemplateFile() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getTemplate() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getDataFilePath() As AbPath
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getDataFile() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getDataDocument() As Document
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setObjectFile(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setObject(ByVal anyType As Object)
        End Sub
    

        Public Overridable Overloads Sub setObjectConfigFile(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setTemplateFile(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setTemplate(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setDataFile(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setData(ByVal value As String)
        End Sub
    

        Public Overridable Overloads Sub setChild()
        End Sub
    

        Public Overridable Overloads Function isChild() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getImportUriPath() As String
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub setImportUriPath(ByVal importUriPath As String)
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Return Nothing
        End Function
    

        Public Overloads Overrides Function getWeblisketSession() As WeblisketSessionInterface
        Return MyBase.getWeblisketSession()
        End Function
    

        Public Overloads Overrides Function getPageContext() As PageContext
        Return MyBase.getPageContext()
        End Function
    

        Public Overloads Overrides Function getPropertiesHashMap() As HashMap
        Return MyBase.getPropertiesHashMap()
        End Function

        Private Function jimpl_TransformInfoHttpInterface_getWeblisketSession_1() As WeblisketSessionInterface Implements TransformInfoHttpInterface.getWeblisketSession
            Return Me.getWeblisketSession()
        End Function

        Private Function jimpl_TransformInfoHttpInterface_getPageContext_2() As PageContext Implements TransformInfoHttpInterface.getPageContext
            Return Me.getPageContext()
        End Function

        Private Function jimpl_TransformInfoHttpInterface_getPropertiesHashMap_3() As HashMap Implements TransformInfoHttpInterface.getPropertiesHashMap
            Return Me.getPropertiesHashMap()
        End Function

        Private Function jimpl_TransformInfoInterface_log_1() As String Implements TransformInfoInterface.log
            Return Me.log()
        End Function

        Private Sub jimpl_TransformInfoInterface_override_2(ByVal jp0 As HashMap) Implements TransformInfoInterface.override
            Me.override(jp0)
        End Sub

        Private Function jimpl_TransformInfoInterface_getName_3() As String Implements TransformInfoInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_TransformInfoInterface_setStoreName_4(ByVal jp0 As String) Implements TransformInfoInterface.setStoreName
            Me.setStoreName(jp0)
        End Sub

        Private Function jimpl_TransformInfoInterface_getStoreName_5() As String Implements TransformInfoInterface.getStoreName
            Return Me.getStoreName()
        End Function

        Private Function jimpl_TransformInfoInterface_getObjectFile_6() As String Implements TransformInfoInterface.getObjectFile
            Return Me.getObjectFile()
        End Function

        Private Function jimpl_TransformInfoInterface_getObject_7() As Object Implements TransformInfoInterface.getObject
            Return Me.getObject()
        End Function

        Private Function jimpl_TransformInfoInterface_getTemplateFilePath_8() As AbPath Implements TransformInfoInterface.getTemplateFilePath
            Return Me.getTemplateFilePath()
        End Function

        Private Function jimpl_TransformInfoInterface_getTemplateFile_9() As String Implements TransformInfoInterface.getTemplateFile
            Return Me.getTemplateFile()
        End Function

        Private Function jimpl_TransformInfoInterface_getTemplate_10() As String Implements TransformInfoInterface.getTemplate
            Return Me.getTemplate()
        End Function

        Private Function jimpl_TransformInfoInterface_getDataFilePath_11() As AbPath Implements TransformInfoInterface.getDataFilePath
            Return Me.getDataFilePath()
        End Function

        Private Function jimpl_TransformInfoInterface_getDataFile_12() As String Implements TransformInfoInterface.getDataFile
            Return Me.getDataFile()
        End Function

        Private Function jimpl_TransformInfoInterface_getDataDocument_13() As Document Implements TransformInfoInterface.getDataDocument
            Return Me.getDataDocument()
        End Function

        Private Sub jimpl_TransformInfoInterface_setName_14(ByVal jp0 As String) Implements TransformInfoInterface.setName
            Me.setName(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setObjectFile_15(ByVal jp0 As String) Implements TransformInfoInterface.setObjectFile
            Me.setObjectFile(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setObject_16(ByVal jp0 As Object) Implements TransformInfoInterface.setObject
            Me.setObject(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setObjectConfigInterface_17(ByVal jp0 As TransformInfoObjectConfigInterface) Implements TransformInfoInterface.setObjectConfigInterface
            Me.setObjectConfigInterface(jp0)
        End Sub

        Private Function jimpl_TransformInfoInterface_getObjectConfigInterface_18() As TransformInfoObjectConfigInterface Implements TransformInfoInterface.getObjectConfigInterface
            Return Me.getObjectConfigInterface()
        End Function

        Private Sub jimpl_TransformInfoInterface_setTemplateFile_19(ByVal jp0 As String) Implements TransformInfoInterface.setTemplateFile
            Me.setTemplateFile(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setTemplate_20(ByVal jp0 As String) Implements TransformInfoInterface.setTemplate
            Me.setTemplate(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setDataFile_21(ByVal jp0 As String) Implements TransformInfoInterface.setDataFile
            Me.setDataFile(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setData_22(ByVal jp0 As String) Implements TransformInfoInterface.setData
            Me.setData(jp0)
        End Sub

        Private Sub jimpl_TransformInfoInterface_setChild_23() Implements TransformInfoInterface.setChild
            Me.setChild()
        End Sub

        Private Function jimpl_TransformInfoInterface_isChild_24() As Boolean Implements TransformInfoInterface.isChild
            Return Me.isChild()
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

