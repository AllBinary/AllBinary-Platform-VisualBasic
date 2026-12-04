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

    Public Class WorkFlowEntity
        Inherits AbSqlBean
        Implements WorkFlowEntityInterface
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_tableName As String
        Public f_METHOD_GET As String
        Public f_METHOD_UPDATE As String

        Private Sub jfields_WorkFlowEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
            Me.f_tableName = "workflows"
            Me.f_METHOD_GET = "get()"
            Me.f_METHOD_UPDATE = "update"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_WorkFlowEntity()
        
        Me.setTableName(Me.f_tableName)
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
    

        Public Overridable Overloads Sub delete(ByVal name As String, ByVal storeName As String)
        Try
            Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
            keysAndValues.put(WorkFlowData.getInstance().f_NAME, name)
            keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
            MyBase.deleteWhere(keysAndValues)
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
    

        Public Overridable Overloads Function [get](ByVal name As String, ByVal storeName As String) As WorkFlowInterface
        Try
            Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
            keysAndValues.put(WorkFlowData.getInstance().f_NAME, name)
            keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
            Dim hashMap As HashMap = MyBase.getRow(keysAndValues)
            Return CType(DbWorkFlowFactory.getInstance().getInstance(Me.f_abeClientInformation, hashMap), WorkFlowInterface)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_METHOD_GET, e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_METHOD_GET, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [get](ByVal storeName As String) As BasicArrayList
        Try
            Dim workFlowsVector As BasicArrayList = New BasicArrayListD()
            Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
            keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
            Dim hashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
            Dim size As Integer = hashMapVector.size()
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim workFlowHashMap As HashMap = CType(hashMapVector.[get](i), HashMap)
                If workFlowHashMap IsNot Nothing Then
                    workFlowsVector.add(DbWorkFlowFactory.getInstance().getInstance(Me.f_abeClientInformation, workFlowHashMap))
                End If
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            Return workFlowsVector
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_METHOD_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        Try
            Dim wherekeysAndValues As HashMap = StdUtil.getInstance().createHashMap()
            wherekeysAndValues.put(WorkFlowData.getInstance().f_NAME, CType(updatedValues.[get](WorkFlowData.getInstance().f_NAME), String))
            wherekeysAndValues.put(StoreFrontData.getInstance().f_NAME, CType(updatedValues.[get](StoreFrontData.getInstance().f_NAME), String))
            MyBase.updateWhere(wherekeysAndValues, updatedValues)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_METHOD_UPDATE, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim workFlowData_ As WorkFlowData = WorkFlowData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(workFlowData_.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(StoreFrontData.getInstance().f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DynamicObjectData.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(workFlowData_.f_DATA).append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(workFlowData_.f_NAME).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_WorkFlowEntityInterface_get_1(ByVal jp0 As String) As BasicArrayList Implements WorkFlowEntityInterface.[get]
            Return Me.[get](jp0)
        End Function

        Private Function jimpl_WorkFlowEntityInterface_get_2(ByVal jp0 As String, ByVal jp1 As String) As WorkFlowInterface Implements WorkFlowEntityInterface.[get]
            Return Me.[get](jp0, jp1)
        End Function

        Private Sub jimpl_WorkFlowEntityInterface_delete_3(ByVal jp0 As String, ByVal jp1 As String) Implements WorkFlowEntityInterface.delete
            Me.delete(jp0, jp1)
        End Sub

        Private Sub jimpl_WorkFlowEntityInterface_insert_4(ByVal jp0 As BasicArrayList) Implements WorkFlowEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_WorkFlowEntityInterface_update_5(ByVal jp0 As HashMap) Implements WorkFlowEntityInterface.update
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

