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

    Public Class TransactionEntity
        Inherits AbSqlBean
        Implements TransactionEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_TransactionEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "vtrans"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_TransactionEntity()
        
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
    

        Public Overridable Overloads Sub add(ByVal userName As String, ByVal orderNumber As String, ByVal paymentTransactionInterface_ As PaymentTransactionInterface)
        Try
            Dim values As BasicArrayList = New BasicArrayListD()
            values.add(orderNumber)
            values.add(userName)
            values.addAllList(paymentTransactionInterface_.toVector())
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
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
    

        Public Overloads Function createTableStatement() As String
        Dim paymentTransactionKeysFactory_ As PaymentTransactionKeysFactory = PaymentTransactionKeysFactory.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(OrderData.f_ID).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(UserData.f_USERNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_TRXTYPE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_TENDER)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ACCT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EXPDATE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_AMT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_AUTHCODE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_MICR)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_CHECKNUM)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_NAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_STREET)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_CITY)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_STATE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ZIP)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_DL)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_EMAIL)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_COMMENT1)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_COMMENT2)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ORIGID)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_PONUM)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_DESC)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_DESC1TO4)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_INVNUM)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPTOZIP)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SWIPE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_TAXAMT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_COMMCARD)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_DUTYAMT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_FREIGHTAMT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ORDERDATE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_TAXEXEMPT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_COUNTRYCODE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_CUSTCODE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_CVV2)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ABA)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_ACCTTYPE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_DISCOUNT)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_FIRSTNAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_LASTNAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPFROMZIP)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_PRENOTE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_CHKTYPE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_DOB)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_PHONENUM)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SS)).append(" VARCHAR(30) NOT NULL,").append(JR.toString(paymentTransactionKeysFactory_.f_COMPANYNAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_COUNTRY)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPTOCITY)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPTOFIRSTNAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPTOLASTNAME)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPTOSTATE)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SHIPTOSTREET)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SPECIAL1)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SPECIAL2)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(JR.toString(paymentTransactionKeysFactory_.f_SPECIAL3)).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(EntryData.getInstance().f_LASTMODIFIED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(EntryData.getInstance().f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(OrderData.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Sub jimpl_TransactionEntityInterface_remove_1(ByVal jp0 As String, ByVal jp1 As String) Implements TransactionEntityInterface.remove
            Me.remove(jp0, jp1)
        End Sub

        Private Sub jimpl_TransactionEntityInterface_add_2(ByVal jp0 As String, ByVal jp1 As String, ByVal jp2 As PaymentTransactionInterface) Implements TransactionEntityInterface.add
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

