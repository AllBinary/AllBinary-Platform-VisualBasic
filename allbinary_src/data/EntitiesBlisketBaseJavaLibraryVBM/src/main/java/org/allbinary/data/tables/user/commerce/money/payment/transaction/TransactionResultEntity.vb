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

    Public Class TransactionResultEntity
        Inherits AbSqlBean
        Implements TransactionResultEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_TransactionResultEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "vresults"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_TransactionResultEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal userName As String, ByVal orderNumber As String)
        Try
            Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
            whereHashMap.put(OrderData.f_ID, CType(orderNumber, String))
            whereHashMap.put(UserData.f_USERNAME, userName)
            MyBase.deleteWhere(whereHashMap)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "remove")
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "remove", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub add(ByVal userName As String, ByVal orderNumber As String, ByVal transactionResultInterface_ As TransactionResultInterface)
        Try
            Dim values As BasicArrayList = New BasicArrayListD()
            values.add(orderNumber)
            values.add(userName)
            values.addAllList(transactionResultInterface_.getValues())
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JR.toString(JR.boxLong(calendar_.getTimeInMillis()))
            values.add(time)
            values.add(time)
            MyBase.insert(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "add")
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "add", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getTransactionResultInterface(ByVal orderNumber As String) As TransactionResultInterface
        Try
            Dim resultHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim updateKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            updateKeyAndValue.put(OrderData.f_ID, orderNumber)
            resultHashMap = MyBase.getRow(updateKeyAndValue)
            If resultHashMap IsNot Nothing Then
                Dim transactionResult_ As TransactionResult = New TransactionResult(resultHashMap)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "getTransactionResultInterface")
                End If
                Return CType(transactionResult_, TransactionResultInterface)
            Else
                Return Nothing
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "getTransactionResultInterface", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function createTableStatement() As String
        Dim paymentTransactionKeysFactory_ As PaymentTransactionKeysFactory = PaymentTransactionKeysFactory.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(OrderData.f_ID).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(UserData.f_USERNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_RESULT)).append(Me.f_sqlTypeStrings.f_MAX_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_PNREF)).append(Me.f_sqlTypeStrings.f_TWELVE_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_RESPMSG)).append(Me.f_sqlTypeStrings.f_BLOB_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_AUTHCODE)).append(Me.f_sqlTypeStrings.f_SIX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_AVSADDR)).append(Me.f_sqlTypeStrings.f_ONE_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_AVSZIP)).append(Me.f_sqlTypeStrings.f_ONE_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ORIGRESULT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_STATUS)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_FRAUDCODE)).append(Me.f_sqlTypeStrings.f_TWO_INT_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_FRAUDMSG)).append(Me.f_sqlTypeStrings.f_MAX_INT_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_ERRCODE)).append(Me.f_sqlTypeStrings.f_MAX_INT_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_SCORE)).append(Me.f_sqlTypeStrings.f_THREE_INT_NOT_NULL)
        stringBuffer.append(JR.toString(paymentTransactionKeysFactory_.f_REASON1)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_REASON2)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_REASON3))
        stringBuffer.append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION1)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION2)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION3)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION4)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION5)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION6)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXCEPTION7)).append(Me.f_sqlTypeStrings.f_FOUR_INT_NOT_NULL).append(EntryData.getInstance().f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(OrderData.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_TransactionResultEntityInterface_getTransactionResultInterface_1(ByVal jp0 As String) As TransactionResultInterface Implements TransactionResultEntityInterface.getTransactionResultInterface
            Return Me.getTransactionResultInterface(jp0)
        End Function

        Private Sub jimpl_TransactionResultEntityInterface_remove_2(ByVal jp0 As String, ByVal jp1 As String) Implements TransactionResultEntityInterface.remove
            Me.remove(jp0, jp1)
        End Sub

        Private Sub jimpl_TransactionResultEntityInterface_add_3(ByVal jp0 As String, ByVal jp1 As String, ByVal jp2 As TransactionResultInterface) Implements TransactionResultEntityInterface.add
            Me.add(jp0, jp1, jp2)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

