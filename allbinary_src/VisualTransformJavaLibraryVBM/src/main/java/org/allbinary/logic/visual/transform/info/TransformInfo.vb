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

    Public Class TransformInfo
        Implements TransformInfoInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_isChild As Boolean
        Public f_name As String
        Public f_storeName As String
        Public f_objectFileName As String
        Public f_anyType As Object
        Public f_objectConfigFileName As String
        Public f_objectConfigInterface As TransformInfoObjectConfigInterface
        Public f_template As String
        Public f_templateFileName As String
        Public f_dataFileName As String
        Public f_data As String

        Private Sub jfields_TransformInfo()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
            Me.f_isChild = False
            Me.f_data = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Sub New()
            Me.jfields_TransformInfo()
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_TransformInfo()
        Me.setName(name)
        End Sub
    

        Public Sub New(ByVal name As String, ByVal objectFileName As String, ByVal objectConfigFileName As String, ByVal templateFileName As String, ByVal dataFileName As String)
            Me.jfields_TransformInfo()
        Me.setName(name)
        Me.setObjectFile(objectFileName)
        Me.setObjectConfigFile(objectConfigFileName)
        Me.setTemplateFile(templateFileName)
        Me.setDataFile(dataFileName)
        End Sub
    

        Public Overridable Overloads Sub override(ByVal hashMap As HashMap)
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        Dim aName As String = CType(hashMap.[get](transformInfoData_.f_NAME), String)
        If Not (stringValidationUtil_.isEmpty(aName)) Then
            Me.f_name = aName
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("TransformInfo properties overridden for: ")
            stringBuffer.append(Me.getName())
            stringBuffer.append(("" & ChrW(10) & " properties: "))
            stringBuffer.append(JR.toString(hashMap))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "override(HashMap hashMap)")
        End If
        Dim aStoreName As String = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If Not (stringValidationUtil_.isEmpty(aStoreName)) Then
            Me.f_storeName = aStoreName
        End If
        Dim aObjectFileName As String = CType(hashMap.[get](transformInfoData_.f_OBJECTFILENAME), String)
        If Not (stringValidationUtil_.isEmpty(aObjectFileName)) Then
            Me.f_objectFileName = aObjectFileName
        End If
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(Me.f_storeName)
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Dim fileAbPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        Dim aObject As String = CType(hashMap.[get](transformInfoData_.f_OBJECT), String)
        If Not (stringValidationUtil_.isEmpty(aObject)) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TransformInfo override view Object for: " & JR.str(Me.getName()), Me, "override(HashMap hashMap)")
            End If
            Dim fileDataString As String = New CryptFileReader(TransformInfoObjectData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoObjectData.getInstance().f_ENCRYPTED_EXTENSION).[get](New AbPath(JR.toString(fileAbPath), aObject))
            If fileDataString IsNot Nothing Then
                Me.f_anyType = fileDataString
            End If
        End If
        If Not (stringValidationUtil_.isEmpty(CType(hashMap.[get](transformInfoData_.f_OBJECTCONFIG), String))) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TransformInfo override ObjectConfig for: " & JR.str(Me.getName()), Me, "override(HashMap hashMap)")
            End If
            Me.setObjectConfig(CType(hashMap.[get](transformInfoData_.f_OBJECTCONFIG), String))
        End If
        Dim objectConfigFileName As String = CType(hashMap.[get](transformInfoData_.f_OBJECTCONFIGFILENAME), String)
        If Not (stringValidationUtil_.isEmpty(objectConfigFileName)) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TransformInfo override ObjectConfig File for: " & JR.str(Me.getName()), Me, "override(HashMap hashMap)")
            End If
            Me.setObjectConfigFile(objectConfigFileName)
        End If
        Dim type As String = CType(hashMap.[get](OutputTypeData.getInstance().f_NAME), String)
        If Not (stringValidationUtil_.isEmpty(type)) Then
            If Me.getObjectConfigInterface() Is Nothing Then
                Me.setObjectConfigInterface(New TransformInfoObjectConfig(Me))
            End If
            Me.getObjectConfigInterface().setOutputTypeName(type)
        End If
        Dim aTemplateFileName As String = CType(hashMap.[get](transformInfoData_.f_TEMPLATEFILENAME), String)
        If Not (stringValidationUtil_.isEmpty(aTemplateFileName)) Then
            Me.f_templateFileName = aTemplateFileName
        End If
        Dim aTemplate As String = CType(hashMap.[get](transformInfoData_.f_TEMPLATE), String)
        If Not (stringValidationUtil_.isEmpty(aTemplate)) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TransformInfo override Template for: " & JR.str(Me.getName()), Me, "override(HashMap hashMap)")
            End If
            Dim fileDataString As String = New CryptFileReader(TransformInfoTemplateData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoTemplateData.getInstance().f_ENCRYPTED_EXTENSION).[get](New AbPath(JR.toString(fileAbPath), aTemplate))
            If Not (stringValidationUtil_.isEmpty(fileDataString)) Then
                Me.f_template = fileDataString
            End If
        End If
        Dim aDataFileName As String = CType(hashMap.[get](transformInfoData_.f_DATAFILENAME), String)
        If Not (stringValidationUtil_.isEmpty(aDataFileName)) Then
            Me.f_dataFileName = aDataFileName
        End If
        Dim aData As String = CType(hashMap.[get](transformInfoData_.f_DATA), String)
        If Not (stringValidationUtil_.isEmpty(aData)) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("TransformInfo override Data for: " & JR.str(Me.getName()), Me, "override(HashMap hashMap)")
            End If
            Dim fileDataString As String = New CryptFileReader(TransformInfoDataData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoDataData.getInstance().f_ENCRYPTED_EXTENSION).[get](New AbPath(JR.toString(fileAbPath), aData))
            If Not (stringValidationUtil_.isEmpty(fileDataString)) Then
                Me.f_data = fileDataString
            End If
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            stringBuffer = New StringMaker()
            stringBuffer.append("Name: ")
            stringBuffer.append(aName)
            stringBuffer.append(("" & ChrW(10) & "Temp Object File: "))
            stringBuffer.append(aObject)
            stringBuffer.append(("" & ChrW(10) & "Temp Object Config File: "))
            stringBuffer.append(JR.toString(Me.getObjectConfigFilePath()))
            stringBuffer.append(("" & ChrW(10) & "Temp Template File: "))
            stringBuffer.append(aTemplate)
            stringBuffer.append(("" & ChrW(10) & "Temp Data File: "))
            stringBuffer.append(aData)
            stringBuffer.append(("" & ChrW(10) & "Store Name: "))
            stringBuffer.append(aStoreName)
            stringBuffer.append(("" & ChrW(10) & "ObjectFile: "))
            stringBuffer.append(Me.getObjectFile())
            stringBuffer.append("->TransformInfo")
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "TransformInfoInterface(HashMap)")
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
            Me.f_logUtil.putF(Me.log(), Me, "override")
        End If
        End Sub
    

        Public Overridable Overloads Function log() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Name: ")
        stringBuffer.append(Me.f_name)
        stringBuffer.append(("" & ChrW(10) & "Object File: "))
        stringBuffer.append(Me.f_objectFileName)
        stringBuffer.append(("" & ChrW(10) & "Object Config File Path: "))
        stringBuffer.append(Me.getObjectConfigFile())
        stringBuffer.append(("" & ChrW(10) & "Template File: "))
        stringBuffer.append(Me.f_templateFileName)
        stringBuffer.append(("" & ChrW(10) & "Data File: "))
        stringBuffer.append(Me.f_dataFileName)
        stringBuffer.append(("" & ChrW(10) & "Store Name: "))
        stringBuffer.append(Me.f_storeName)
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append(Me.getObjectFile())
        stringBuffer.append("->TransformInfo")
        stringBuffer.append("TransformInfoInterface(HashMap)")
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overridable Overloads Function getStoreName() As String
        Return Me.f_storeName
        End Function
    

        Public Overridable Overloads Sub setObject(ByVal anyType As Object)
        Me.f_anyType = anyType
        End Sub
    

        Public Overridable Overloads Sub setObjectFile(ByVal value As String)
        Me.f_objectFileName = value
        End Sub
    

        Public Overridable Overloads Sub setTemplate(ByVal value As String)
        Me.f_template = value
        End Sub
    

        Public Overridable Overloads Sub setTemplateFile(ByVal value As String)
        Me.f_templateFileName = value
        End Sub
    

        Public Overridable Overloads Sub setObjectConfigFileName(ByVal value As String)
        Me.f_objectConfigFileName = value
        End Sub
    

        Public Overridable Overloads Sub setObjectConfigFile(ByVal value As String)
        Me.f_objectConfigFileName = value
        Me.setObjectConfigInterface(TransformInfoObjectConfigAndManipulatorFactory.getInstance().getInstance(Me.f_abeClientInformation, Me, Me.getObjectConfigFilePath()))
        End Sub
    

        Public Overridable Overloads Sub setObjectConfig(ByVal value As String)
        Dim document_ As Document = DomDocumentHelper.create(value)
        Me.setObjectConfigInterface(TransformInfoObjectConfigAndManipulatorFactory.getInstance().getInstance(Me.f_abeClientInformation, Me, document_))
        End Sub
    

        Public Overridable Overloads Sub setDataFile(ByVal value As String)
        Me.f_dataFileName = value
        End Sub
    

        Public Overridable Overloads Sub setData(ByVal value As String)
        Me.f_data = value
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getObject() As Object
        Return Me.f_anyType
        End Function
    

        Public Overridable Overloads Function getObjectFile() As String
        Return Me.f_objectFileName
        End Function
    

        Public Overridable Overloads Function getTemplate() As String
        Return Me.f_template
        End Function
    

        Public Overridable Overloads Function getTemplateFile() As String
        Return Me.f_templateFileName
        End Function
    

        Public Overridable Overloads Function getTemplateFilePath() As AbPath
        Return New AbFilePath(Me.getTemplateFile())
        End Function
    

        Public Overridable Overloads Function getObjectConfigFilePath() As AbPath
        Return New AbFilePath(Me.getObjectConfigFile())
        End Function
    

        Public Overridable Overloads Function getDataFilePath() As AbPath
        Return New AbFilePath(Me.getDataFile())
        End Function
    

        Public Overridable Overloads Function getObjectConfigFile() As String
        Return Me.f_objectConfigFileName
        End Function
    

        Public Overloads Function getData() As String
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        Dim dataFileString As String = Me.getDataFile()
        If Not (stringValidationUtil_.isEmpty(dataFileString)) Then
            Try
                Dim fileData As String = New CryptFileReader(TransformInfoDataData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoDataData.getInstance().f_ENCRYPTED_EXTENSION).[get](Me.getDataFilePath())
                If Not (stringValidationUtil_.isEmpty(Me.f_data)) Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Me.f_logUtil.putF("Data File overriding existing data: " & JR.str(Me.getDataFilePath()), Me, "getData()")
                    End If
                End If
                Me.f_data = fileData
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                    Me.f_logUtil.put("Could Not Load Data from: " & JR.str(Me.getDataFile()), Me, "getData()", e)
                End If
                Else
                    Throw
                End If
            End Try
        End If
        Try
            If Not (stringValidationUtil_.isEmpty(Me.f_data)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                    Me.f_logUtil.putF("Data: " & JR.str(XmlDocumentHelper.toString(DomDocumentHelper.create(Me.f_data))), Me, "getData()")
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("Name: ")
                    stringBuffer.append(Me.f_name)
                    stringBuffer.append(("" & ChrW(10) & "Empty Data For: "))
                    stringBuffer.append(dataFileString)
                    stringBuffer.append(("" & ChrW(10) & "Path: "))
                    stringBuffer.append(Me.getDataFilePath().toFileSystemString())
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "getData()")
                    End If
                End If
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Could Not Preview Data: " & JR.str(Me.f_data), Me, "getData()", e)
            End If
            Else
                Throw
            End If
        End Try
        Return Me.f_data
        End Function
    

        Public Overridable Overloads Function getDataDocument() As Document
        Dim localData As String = Me.getData()
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        If stringValidationUtil_.isEmpty(localData) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.putF("No Data So Creating New Document", Me, "getDataDocument()")
            End If
            Return DomDocumentHelper.create()
        Else
            Dim document_ As Document = DomDocumentHelper.create(localData)
            Return document_
        End If
        End Function
    

        Public Overridable Overloads Function getDataFile() As String
        Return Me.f_dataFileName
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(transformInfoData_.f_NAME, Me.f_name)
        hashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
        hashMap.put(transformInfoData_.f_OBJECTFILENAME, Me.f_objectFileName)
        hashMap.put(transformInfoData_.f_OBJECT, Me.f_anyType)
        hashMap.put(transformInfoData_.f_OBJECTCONFIGFILENAME, Me.getObjectConfigFile())
        hashMap.put(transformInfoData_.f_OBJECTCONFIG, Encoder.encode(JString.getBytes(JR.toString(Me.getObjectConfigInterface()))))
        hashMap.put(transformInfoData_.f_TEMPLATEFILENAME, Me.f_templateFileName)
        hashMap.put(transformInfoData_.f_TEMPLATE, Me.f_template)
        hashMap.put(transformInfoData_.f_DATAFILENAME, Me.f_dataFileName)
        hashMap.put(transformInfoData_.f_DATA, Encoder.encode(JString.getBytes(Me.f_data)))
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        hashMap.put(EntryData.getInstance().f_LASTMODIFIED, time)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        vector_.add(Me.f_name)
        vector_.add(Me.f_storeName)
        vector_.add(Me.f_objectFileName)
        vector_.add(Me.f_anyType)
        vector_.add(Me.getObjectConfigFile())
        vector_.add(Encoder.encode(JString.getBytes(JR.toString(Me.getObjectConfigInterface()))))
        vector_.add(Me.f_templateFileName)
        vector_.add(Me.f_template)
        vector_.add(Me.f_dataFileName)
        vector_.add(Encoder.encode(JString.getBytes(Me.f_data)))
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        vector_.add(time)
        vector_.add(time)
        Return vector_
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getName())
        End Function
    

        Public Overridable Overloads Sub setChild()
        Me.f_isChild = True
        End Sub
    

        Public Overridable Overloads Function isChild() As Boolean
        Return Me.f_isChild
        End Function
    

        Public Overridable Overloads Function getObjectConfigInterface() As TransformInfoObjectConfigInterface
        Return Me.f_objectConfigInterface
        End Function
    

        Public Overridable Overloads Sub setObjectConfigInterface(ByVal objectConfigInterface As TransformInfoObjectConfigInterface)
        Me.f_objectConfigInterface = objectConfigInterface
        End Sub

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

