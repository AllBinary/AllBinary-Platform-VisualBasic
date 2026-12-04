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

    Public Class StoreFrontsEntity
        Inherits AbSqlBean
        Implements StoreFrontsEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_StoreFrontsEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "storefronts"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_StoreFrontsEntity()
        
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
            MyBase.deleteWhere(StoreFrontData.getInstance().f_NAME, value)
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
    

        Public Overridable Overloads Function getStoreFrontInterface(ByVal name As String) As StoreFront
        Dim keysAndValues As HashMap = StdUtil.getInstance().createHashMap()
        keysAndValues.put(StoreFrontData.getInstance().f_NAME, name)
        Dim storeHashMap As HashMap = MyBase.getRow(keysAndValues)
        If storeHashMap IsNot Nothing Then
            Return New StoreFront(storeHashMap)
        Else
            Return New StoreFront()
        End If
        End Function
    

        Public Overridable Overloads Function getStoreFrontNames() As BasicArrayList
        Dim storeFrontNames As BasicArrayList = MyBase.getColumn(StoreFrontData.getInstance().f_NAME)
        Return storeFrontNames
        End Function
    

        Public Overridable Overloads Sub update(ByVal updatedValues As HashMap)
        MyBase.updateWhere(StoreFrontData.getInstance().f_NAME, CType(updatedValues.[get](StoreFrontData.getInstance().f_NAME), String), updatedValues)
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim storeFrontData_ As StoreFrontData = StoreFrontData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(storeFrontData_.f_NAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_SIXTY_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_HOMEHOSTNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_HOMEHOSTNAMEPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_HOSTNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_HOSTNAMEPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTHOMEHOSTNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTHOMEHOSTNAMEPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTHOSTNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTHOSTNAMEPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_IMAGEPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_STATICPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_CATEGORYPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_INVENTORYCONTROL)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_CONFIGURATION)
        stringBuffer.append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_SUBSTORES)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TAGLOCATION)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_PACKAGELOCATION)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_FTP)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_FTPPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_FTPUSERNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_FTPPASSWORD)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTFTP)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTFTPPATH)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTFTPUSERNAME)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(storeFrontData_.f_TESTFTPPASSWORD)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().f_TIMECREATED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(EntryData.getInstance().getInstance().f_LASTMODIFIED)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(storeFrontData_.f_NAME)
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_StoreFrontsEntityInterface_getStoreFrontInterface_1(ByVal jp0 As String) As StoreFrontInterface Implements StoreFrontsEntityInterface.getStoreFrontInterface
            Return Me.getStoreFrontInterface(jp0)
        End Function

        Private Function jimpl_StoreFrontsEntityInterface_getStoreFrontNames_2() As BasicArrayList Implements StoreFrontsEntityInterface.getStoreFrontNames
            Return Me.getStoreFrontNames()
        End Function

        Private Sub jimpl_StoreFrontsEntityInterface_delete_3(ByVal jp0 As String) Implements StoreFrontsEntityInterface.delete
            Me.delete(jp0)
        End Sub

        Private Sub jimpl_StoreFrontsEntityInterface_insert_4(ByVal jp0 As BasicArrayList) Implements StoreFrontsEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Sub jimpl_StoreFrontsEntityInterface_update_5(ByVal jp0 As HashMap) Implements StoreFrontsEntityInterface.update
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

