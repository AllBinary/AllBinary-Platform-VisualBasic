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

    Public Class AdvertisementCampaignInternalEntity
        Inherits AbSqlBean
        Implements AdvertisementCampaignInternalEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_AdvertisementCampaignInternalEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "adCampaignInternal"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_AdvertisementCampaignInternalEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Sub delete(ByVal value As String)
        Try
            MyBase.deleteWhere(StoreFrontData.getInstance().f_NAME, value)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, Me.f_commonStrings.f_delete_u0)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_delete_u0, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getCampaignsInStore(ByVal storeName As String) As AdvertisementCampaignsInterface
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
        Dim hashMapVector As BasicArrayList = MyBase.getRows(keysAndValues)
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = hashMapVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim hashMap As HashMap = CType(hashMapVector.[get](index), HashMap)
            If hashMap IsNot Nothing Then
                vector_.add(CType(New AdvertisementCampaign(hashMap), AdvertisementCampaignInterface))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return CType(New AdvertisementCampaigns(vector_), AdvertisementCampaignsInterface)
        End Function
    

        Public Overridable Overloads Function [get](ByVal storeName As String, ByVal name As String) As AdvertisementCampaignInterface
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, storeName)
        keysAndValues.put(AdvertisementCampaignData.getInstance().f_NAME, name)
        Dim hashMap As HashMap = MyBase.getRow(keysAndValues)
        If hashMap IsNot Nothing Then
            Return CType(New AdvertisementCampaign(hashMap), AdvertisementCampaignInterface)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(EntryData.getInstance().getInstance().f_ID, CType(updatedValues.[get](EntryData.getInstance().getInstance().f_ID), String), updatedValues)
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim entryData_ As EntryData = EntryData.getInstance().getInstance()
        Dim advertisementCampaignData_ As AdvertisementCampaignData = AdvertisementCampaignData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.getTableName())
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(entryData_.f_ID).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(StoreFrontData.getInstance().f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(advertisementCampaignData_.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(advertisementCampaignData_.f_DESCRIPTION).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(advertisementCampaignData_.f_CONFIG).append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL).append(TimeData.getInstance().f_START).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(TimeData.getInstance().f_END).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(entryData_.f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(entryData_.f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(entryData_.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Dim returnStr As String = MyBase.createTable(Me.createTableStatement())
        Return returnStr
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub

        Private Sub jimpl_AdvertisementCampaignInternalEntityInterface_delete_1(ByVal jp0 As String) Implements AdvertisementCampaignInternalEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_AdvertisementCampaignInternalEntityInterface_insert_2(ByVal jp0 As BasicArrayList) Implements AdvertisementCampaignInternalEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_AdvertisementCampaignInternalEntityInterface_update_3(ByVal jp0 As HashMap) Implements AdvertisementCampaignInternalEntityInterface.update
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

