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

    Public Class TransformInfoHttp
        Inherits TransformInfo
        Implements TransformInfoHttpInterface
        Public f_logUtil As LogUtil
        Public f_abContext As AbContext

        Private Sub jfields_TransformInfoHttp()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext, ByVal crud As Boolean)
            MyBase.New()
            Me.jfields_TransformInfoHttp()
        
        Me.f_abContext = New AbContext(propertiesHashMap, pageContext)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, "Constructor(HashMap, PageContext, boolean)")
        End If
        Me.override(propertiesHashMap)
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New()
            Me.jfields_TransformInfoHttp()
        
        Me.f_abContext = New AbContext(propertiesHashMap, pageContext)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, "Constructor(HttpServletRequest, HashMap, PageContext)")
        End If
        Me.[set](New RequestParams(CType(request, HttpServletRequest)).toHashMap())
        Me.override(propertiesHashMap)
        End Sub
    

        Public Sub New(ByVal databaseHashMap As HashMap, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New()
            Me.jfields_TransformInfoHttp()
        
        Me.f_abContext = New AbContext(propertiesHashMap, pageContext)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, "Constructor(HashMap, HashMap, PageContext)")
        End If
        Me.[set](databaseHashMap)
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New()
            Me.jfields_TransformInfoHttp()
        
        Me.f_abContext = New AbContext(propertiesHashMap, pageContext)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(propertiesHashMap)), Me, "Constructor(HashMap, PageContext)")
        End If
        Me.[set](propertiesHashMap)
        End Sub
    

        Public Sub New(ByVal parentViewOfThisTransformInfoInterface As TransformInfoHttp)
            MyBase.New()
            Me.jfields_TransformInfoHttp()
        
        Me.f_abContext = New AbContext(parentViewOfThisTransformInfoInterface.getPropertiesHashMap(), parentViewOfThisTransformInfoInterface.getPageContext())
        End Sub
    

        Public Overloads Sub [set](ByVal hashMap As HashMap)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Properties HashMap: " & JR.str(JR.toString(hashMap)), Me, "set()")
        End If
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Me.setName(CType(hashMap.[get](transformInfoData_.f_NAME), String))
        Me.setStoreName(CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String))
        Me.setObjectFile(CType(hashMap.[get](transformInfoData_.f_OBJECTFILENAME), String))
        Me.setObject(CType(hashMap.[get](transformInfoData_.f_OBJECT), String))
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        Dim objectConfigString As String = CType(hashMap.[get](transformInfoData_.f_OBJECTCONFIG), String)
        If stringValidationUtil_.isValidRequired(objectConfigString, 10, AbSqlData.f_MAXBLOB) Then
            Me.setObjectConfig(objectConfigString)
        Else
            Me.setObjectConfig(JR.toString(New TransformInfoObjectConfig(Me)))
        End If
        If Not (stringValidationUtil_.isEmpty(CType(hashMap.[get](transformInfoData_.f_OBJECTCONFIGFILENAME), String))) Then
            Me.setObjectConfigFile(CType(hashMap.[get](transformInfoData_.f_OBJECTCONFIGFILENAME), String))
        End If
        Me.setTemplateFile(CType(hashMap.[get](transformInfoData_.f_TEMPLATEFILENAME), String))
        Me.setTemplate(CType(hashMap.[get](transformInfoData_.f_TEMPLATE), String))
        Me.setDataFile(CType(hashMap.[get](transformInfoData_.f_DATAFILENAME), String))
        Me.setData(CType(hashMap.[get](transformInfoData_.f_DATA), String))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
            Me.f_logUtil.putF(Me.log(), Me, "set()")
        End If
        End Sub
    

        Public Overridable Overloads Function getWeblisketSession() As WeblisketSessionInterface
        Return Me.f_abContext.getWeblisketSession()
        End Function
    

        Public Overridable Overloads Function getPageContext() As PageContext
        Return Me.f_abContext.getPageContext()
        End Function
    

        Public Overridable Overloads Function getPropertiesHashMap() As HashMap
        Return Me.f_abContext.getPropertiesHashMap()
        End Function
    

        Public Overloads Overrides Function getTemplateFilePath() As AbPath
        Return New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH), Me.getTemplateFile())
        End Function
    

        Public Overloads Overrides Function getObjectConfigFilePath() As AbPath
        Return New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH), Me.getObjectConfigFile())
        End Function
    

        Public Overloads Overrides Function getDataFilePath() As AbPath
        Return New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH), Me.getDataFile())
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

