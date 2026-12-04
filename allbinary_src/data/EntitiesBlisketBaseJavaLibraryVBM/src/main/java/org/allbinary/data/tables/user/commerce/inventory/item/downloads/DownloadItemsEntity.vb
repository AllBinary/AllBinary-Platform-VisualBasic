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

    Public Class DownloadItemsEntity
        Inherits AbSqlBean
        Implements DownloadItemsEntityInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_tableName As String

        Private Sub jfields_DownloadItemsEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
            Me.f_tableName = "downloaditems"
        End Sub
    

        Public Sub New()
            MyBase.New(New InventoryDbInitInfo())
            Me.jfields_DownloadItemsEntity()
        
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
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(DownloadItemData.f_ID, value)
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
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(DownloadItemData.f_ID, CType(updatedValues.[get](DownloadItemData.f_ID), String), updatedValues)
        End Sub
    

        Public Overridable Overloads Function getForItem(ByVal id_ As String) As BasicArrayList
        Dim returnVector As BasicArrayList = New BasicArrayListD()
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(Me.f_basicItemData.f_ID, id_)
        Dim vector_ As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim size_ As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size_
            Dim hashMap As HashMap = CType(vector_.[get](index), HashMap)
            returnVector.add(New DownloadableItem(hashMap))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF("Found: " & JR.str(size_), Me, "getForItem")
        End If
        Return returnVector
        End Function
    

        Public Overridable Overloads Function getForItem(ByVal id_ As String, ByVal downloadItemId As String) As BasicArrayList
        Dim returnVector As BasicArrayList = New BasicArrayListD()
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(Me.f_basicItemData.f_ID, id_)
        keysAndValues.put(DownloadItemData.f_ID, downloadItemId)
        Dim vector_ As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim size_ As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size_
            Dim hashMap As HashMap = CType(vector_.[get](index), HashMap)
            returnVector.add(New DownloadableItem(hashMap))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
            Me.f_logUtil.putF("Found: " & JR.str(size_), Me, "getForItem")
        End If
        Return returnVector
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(DownloadItemData.f_ID).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_basicItemData.f_ID).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_ENABLE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DownloadItemData.f_SPECIAL_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DownloadItemData.f_VERSION).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DownloadItemData.f_CHANGES).append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL).append(DownloadItemData.f_SYSTEM).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DownloadItemData.f_PLATFORM).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DownloadItemData.f_LICENSE_FILE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(DownloadItemData.f_FILE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(DownloadItemData.f_SIZE).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(DownloadItemData.f_VALID_TIME).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(DownloadItemData.f_RETRIES).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(DownloadItemData.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Sub jimpl_DownloadItemsEntityInterface_delete_1(ByVal jp0 As String) Implements DownloadItemsEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_DownloadItemsEntityInterface_insert_2(ByVal jp0 As BasicArrayList) Implements DownloadItemsEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_DownloadItemsEntityInterface_update_3(ByVal jp0 As HashMap) Implements DownloadItemsEntityInterface.update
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

