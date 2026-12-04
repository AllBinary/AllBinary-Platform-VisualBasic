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

    Public Class TransformInfoEntity
        Inherits AbSqlBean
        Implements TransformInfoEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_transformInfoFactoryInterface As TransformInfoFactoryInterface
        Public f_transformInfoObjectConfigAndManipulatorFactoryInterface As TransformInfoObjectConfigAndManipulatorFactoryBase
        Public f_transformInfoObjectConfigGeneratorFactoryInterface As TransformInfoObjectConfigGeneratorFactoryInterface

        Private Sub jfields_TransformInfoEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "transforminfo"
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoObjectConfigGeneratorFactoryInterface_ As TransformInfoObjectConfigGeneratorFactoryInterface, ByVal transformInfoObjectConfigAndManipulatorFactoryInterface_ As TransformInfoObjectConfigAndManipulatorFactoryBase, ByVal transformInfoFactoryInterface_ As TransformInfoFactoryInterface)
            MyBase.New(New UserDbInitInfo())
            Me.jfields_TransformInfoEntity()
        
        Me.setTableName(Me.f_tableName)
        Me.f_transformInfoObjectConfigGeneratorFactoryInterface = transformInfoObjectConfigGeneratorFactoryInterface_
        Me.f_transformInfoObjectConfigAndManipulatorFactoryInterface = transformInfoObjectConfigAndManipulatorFactoryInterface_
        Me.f_transformInfoFactoryInterface = transformInfoFactoryInterface_
        End Sub
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        Try
            MyBase.insert(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_INSERT)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_INSERT, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(TransformInfoData.getInstance().f_NAME, value)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_commonStrings.f_delete_u0)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_delete_u0, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function [get](ByVal name As String, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As TransformInfoInterface
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(transformInfoData_.f_NAME, name)
        Dim hashMap As HashMap = MyBase.getRow(keysAndValues)
        If hashMap IsNot Nothing Then
            Dim anyType As Object = hashMap.[get](transformInfoData_.f_OBJECTCONFIG)
            If anyType IsNot Nothing Then
                Dim string_ As String = CType(anyType, String)
                hashMap.put(transformInfoData_.f_OBJECTCONFIG, JString.newString(Encoder.decode(string_)))
            End If
            Dim objectData As Object = hashMap.[get](transformInfoData_.f_DATA)
            If objectData IsNot Nothing Then
                Dim string_ As String = CType(objectData, String)
                hashMap.put(transformInfoData_.f_DATA, JString.newString(Encoder.decode(string_)))
            End If
            Return Me.f_transformInfoFactoryInterface.getInstance(hashMap, propertiesHashMap, pageContext)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function getObjectConfigs(ByVal storeName As String) As BasicArrayList
        Dim objectConfigVector As BasicArrayList = New BasicArrayListD()
        Dim objectConfigColumnVector As BasicArrayList = Me.getColumnWhere(TransformInfoData.getInstance().f_OBJECTCONFIG, StoreFrontData.getInstance().f_NAME, storeName)
        Dim size As Integer = objectConfigColumnVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim objectConfigString As String = CType(objectConfigColumnVector.[get](i), String)
            objectConfigString = JString.newString(Encoder.decode(objectConfigString))
            objectConfigVector.add(Me.f_transformInfoObjectConfigAndManipulatorFactoryInterface.getInstance(Me.f_abeClientInformation, CType(Me, TransformInfoInterface), DomDocumentHelper.create(objectConfigString)))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return objectConfigVector
        End Function
    

        Public Overridable Overloads Function getNames(ByVal storeName As String) As BasicArrayList
        Dim viewNameVector As BasicArrayList = New BasicArrayListD()
        Dim columnVector As BasicArrayList = Me.getColumnWhere(TransformInfoData.getInstance().f_NAME, StoreFrontData.getInstance().f_NAME, storeName)
        Dim size As Integer = columnVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim viewNameString As String = CType(columnVector.[get](i), String)
            viewNameVector.add(viewNameString)
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        Return viewNameVector
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(transformInfoData_.f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(StoreFrontData.getInstance().f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_OBJECTFILENAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_OBJECT)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_OBJECTCONFIGFILENAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_OBJECTCONFIG)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_TEMPLATEFILENAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_TEMPLATE)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_DATAFILENAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(transformInfoData_.f_DATA)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_LASTMODIFIED)
        stringBuffer.append(EntryData.getInstance().f_TIMECREATED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(transformInfoData_.f_NAME)
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(TransformInfoData.getInstance().f_NAME, CType(updatedValues.[get](TransformInfoData.getInstance().f_NAME), String), updatedValues)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_TransformInfoEntityInterface_get_1(ByVal jp0 As String, ByVal jp1 As HashMap, ByVal jp2 As PageContext) As TransformInfoInterface Implements TransformInfoEntityInterface.[get]
            Return Me.[get](jp0, jp1, jp2)
        End Function

        Private Function jimpl_TransformInfoEntityInterface_getObjectConfigs_2(ByVal jp0 As String) As BasicArrayList Implements TransformInfoEntityInterface.getObjectConfigs
            Return Me.getObjectConfigs(jp0)
        End Function

        Private Function jimpl_TransformInfoEntityInterface_getNames_3(ByVal jp0 As String) As BasicArrayList Implements TransformInfoEntityInterface.getNames
            Return Me.getNames(jp0)
        End Function

        Private Sub jimpl_TransformInfoEntityInterface_delete_4(ByVal jp0 As String) Implements TransformInfoEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_TransformInfoEntityInterface_insert_5(ByVal jp0 As BasicArrayList) Implements TransformInfoEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_TransformInfoEntityInterface_update_6(ByVal jp0 As HashMap) Implements TransformInfoEntityInterface.update
            Me.update(jp0)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

