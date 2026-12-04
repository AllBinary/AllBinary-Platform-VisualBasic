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

    Public Class PaymentEntity
        Inherits AbSqlBean
        Implements PaymentEntityInterface
        Public f_logUtil As LogUtil
        Public f_tableName As String

        Private Sub jfields_PaymentEntity()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tableName = "payment"
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_PaymentEntity()
        
        Me.setTableName(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Function getLastId(ByVal userName As String) As String
        Return MyBase.getLargestIntegerInColumnWhere(PaymentData.f_ID, UserData.f_USERNAME, userName)
        End Function
    

        Public Overridable Overloads Sub setDefault(ByVal userName As String, ByVal index As Object)
        Try
            Dim updateKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            Dim whereKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            whereKeyAndValue.put(UserData.f_USERNAME, userName)
            Dim paymentInterface_ As PaymentInterface = Me.getDefault(userName)
            If paymentInterface_ IsNot Nothing Then
                updateKeyAndValue.put(EntryData.getInstance().f_DEFAULT, StringUtil.getInstance().f_EMPTY_STRING)
                whereKeyAndValue.put(PaymentData.f_ID, paymentInterface_.getId())
                MyBase.updateWhere(whereKeyAndValue, updateKeyAndValue)
            End If
            updateKeyAndValue.put(EntryData.getInstance().f_DEFAULT, EntryData.getInstance().f_DEFAULT)
            whereKeyAndValue.put(PaymentData.f_ID, JR.toString(index))
            MyBase.updateWhere(whereKeyAndValue, updateKeyAndValue)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "setDefault")
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "setDefault", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function [get](ByVal userName As String) As BasicArrayList
        Try
            Dim paymentVector As BasicArrayList = New BasicArrayListD()
            Dim keyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            keyAndValue.put(UserData.f_USERNAME, userName)
            Dim paymentList As BasicArrayList = MyBase.getRows(keyAndValue)
            Dim size As Integer = paymentList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim paymentHashMap As HashMap = CType(paymentList.[get](index), HashMap)
                Dim payment_ As Payment = New Payment(paymentHashMap)
                If payment_ IsNot Nothing Then
                    paymentVector.add(payment_)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return paymentVector
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getDefault(ByVal userName As String) As PaymentInterface
        Try
            Dim paymentHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim updateKeyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            updateKeyAndValue.put(EntryData.getInstance().f_DEFAULT, EntryData.getInstance().f_DEFAULT)
            updateKeyAndValue.put(UserData.f_USERNAME, userName)
            paymentHashMap = MyBase.getRow(updateKeyAndValue)
            If paymentHashMap IsNot Nothing Then
                Dim payment_ As Payment = New Payment(paymentHashMap)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                    Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "getDefault")
                End If
                Return CType(payment_, PaymentInterface)
            Else
                Return Nothing
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "getDefault", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub remove(ByVal userName As String, ByVal index As Object)
        Try
            Dim whereHashMap As HashMap = StdUtil.getInstance().createHashMap()
            whereHashMap.put(UserData.f_USERNAME, userName)
            whereHashMap.put(PaymentData.f_ID, CType(JR.toString(index), String))
            MyBase.deleteWhere(whereHashMap)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "remove")
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "remove", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub add(ByVal userName As String, ByVal paymentInterface_ As PaymentInterface)
        Try
            Dim vector_ As BasicArrayList = New BasicArrayListD()
            vector_.add(New PaymentIdGenerator().getNext())
            vector_.add(userName)
            vector_.add(StringUtil.getInstance().f_EMPTY_STRING)
            vector_.add(paymentInterface_.getName())
            vector_.add(paymentInterface_.[getType]())
            vector_.add(paymentInterface_.getExpiration())
            Dim random_ As Integer = New Random().nextInt(SuperCrypt.f_KEYMAX)
            vector_.add(New SuperCrypt(random_).encrypt(paymentInterface_.getNumber()))
            vector_.add(JR.toString(JR.boxInteger(random_)))
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            vector_.add(time)
            MyBase.insert(vector_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_SUCCESS, Me, "add")
            End If
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "add", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function createTableStatement() As String
        Dim entryData_ As EntryData = EntryData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE).append(Me.f_tableName).append(Me.f_sqlStrings.f_START).append(PaymentData.f_ID).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_AUTO_INCREMENT_NOT_NULL).append(UserData.f_USERNAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(entryData_.f_DEFAULT).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(PaymentData.f_NAME).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(PaymentData.f_TYPE).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(PaymentData.f_EXPIRATION).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(PaymentData.f_NUMBER).append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL).append(entryData_.f_ENCRYPTION).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(entryData_.f_TIMECREATED).append(Me.f_sqlTypeStrings.f_MAX_BIG_INT_UNSIGNED_NOT_NULL).append(Me.f_sqlStrings.f_PRIMARY_KEY).append(PaymentData.f_ID).append(Me.f_sqlStrings.f_END)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function createTable() As String
        Return MyBase.createTable(Me.createTableStatement())
        End Function
    

        Public Overridable Overloads Function drop() As String
        Return MyBase.dropTable()
        End Function
    

        Public Overloads Overrides Sub insert(ByVal values As BasicArrayList)
        MyBase.insert(values)
        End Sub
    

        Public Overloads Overrides Function dropTable() As String
        Return MyBase.dropTable()
        End Function

        Private Function jimpl_PaymentEntityInterface_getLastId_1(ByVal jp0 As String) As String Implements PaymentEntityInterface.getLastId
            Return Me.getLastId(jp0)
        End Function

        Private Sub jimpl_PaymentEntityInterface_setDefault_2(ByVal jp0 As String, ByVal jp1 As Object) Implements PaymentEntityInterface.setDefault
            Me.setDefault(jp0, jp1)
        End Sub

        Private Function jimpl_PaymentEntityInterface_getDefault_3(ByVal jp0 As String) As PaymentInterface Implements PaymentEntityInterface.getDefault
            Return Me.getDefault(jp0)
        End Function

        Private Function jimpl_PaymentEntityInterface_get_4(ByVal jp0 As String) As BasicArrayList Implements PaymentEntityInterface.[get]
            Return Me.[get](jp0)
        End Function

        Private Sub jimpl_PaymentEntityInterface_add_5(ByVal jp0 As String, ByVal jp1 As PaymentInterface) Implements PaymentEntityInterface.add
            Me.add(jp0, jp1)
        End Sub

        Private Sub jimpl_PaymentEntityInterface_remove_6(ByVal jp0 As String, ByVal jp1 As Object) Implements PaymentEntityInterface.remove
            Me.remove(jp0, jp1)
        End Sub

        Private Sub jimpl_PaymentEntityInterface_insert_7(ByVal jp0 As BasicArrayList) Implements PaymentEntityInterface.insert
            Me.insert(jp0)
        End Sub

        Private Function jimpl_BasicDataTableInterface_createTable_1() As String Implements BasicDataTableInterface.createTable
            Return Me.createTable()
        End Function

        Private Function jimpl_BasicDataTableInterface_dropTable_2() As String Implements BasicDataTableInterface.dropTable
            Return Me.dropTable()
        End Function
    End Class

End Namespace

