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

    Public Class TransformInfoHttpStore
        Inherits TransformInfoHttp
        Implements TransformInfoHttpStoreInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_TransformInfoHttpStore()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext, True)
            Me.jfields_TransformInfoHttpStore()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Sub New(ByVal databaseHashMap As HashMap, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(databaseHashMap, propertiesHashMap, pageContext)
            Me.jfields_TransformInfoHttpStore()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Database HashMap: ")
            stringBuffer.append(JR.toString(databaseHashMap))
            stringBuffer.append(("" & ChrW(10) & "Properties HashMap: "))
            stringBuffer.append(JR.toString(propertiesHashMap))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "Constructor(HashMap, HashMap , PageContext)")
        End If
        Me.setStoreName(CType(databaseHashMap.[get](StoreFrontData.getInstance().f_NAME), String))
        End Sub
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
            Me.jfields_TransformInfoHttpStore()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.setStoreName(storeFrontInterface_.getName())
        End Sub
    

        Public Overloads Function getPath() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(Me.getStoreName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Overrides Function getTemplateFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getTemplateFile())
        End Function
    

        Public Overloads Overrides Function getObjectConfigFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getObjectConfigFile())
        End Function
    

        Public Overloads Overrides Function getDataFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getDataFile())
        End Function
    

        Public Overloads Overrides Sub setStoreName(ByVal value As String)
        MyBase.setStoreName(value)
        End Sub
    

        Public Overloads Overrides Function getStoreName() As String
        Return MyBase.getStoreName()
        End Function

        Private Sub jimpl_TransformInfoHttpStoreInterface_setStoreName_1(ByVal jp0 As String) Implements TransformInfoHttpStoreInterface.setStoreName
            Me.setStoreName(jp0)
        End Sub

        Private Function jimpl_TransformInfoHttpStoreInterface_getStoreName_2() As String Implements TransformInfoHttpStoreInterface.getStoreName
            Return Me.getStoreName()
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

