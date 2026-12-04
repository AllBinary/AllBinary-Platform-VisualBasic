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

    Public Class InitDbCrypted
        Inherits AbDatabaseManagement
        Public f_logUtil As LogUtil
        Public f_userDbInitInfo As UserDbInitInfo
        Public f_inventoryDbInitInfo As InventoryDbInitInfo
        Public f_historyDbInitInfo As HistoryDbInitInfo
        Public f_staticpagesDbInitInfo As StaticPagesDbInitInfo
        Public f_logDbInitInfo As LogDbInitInfo
        Public f_SQL_FILE As String

        Private Sub jfields_InitDbCrypted()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_SQL_FILE = "initWeblisket.sql"
        End Sub
    

        Public Sub New(ByVal databaseConnectionInfoInterface_ As DatabaseConnectionInfoInterface)
            MyBase.New(CType(databaseConnectionInfoInterface_, DbConnectionInfo))
            Me.jfields_InitDbCrypted()
        
        End Sub
    

        Public Overridable Overloads Function addUsers() As Object
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_METHOD_ADD_USERS)
            Me.f_userDbInitInfo = New UserDbInitInfo()
            Me.f_inventoryDbInitInfo = New InventoryDbInitInfo()
            Me.f_historyDbInitInfo = New HistoryDbInitInfo()
            Me.f_staticpagesDbInitInfo = New StaticPagesDbInitInfo()
            Me.f_logDbInitInfo = New LogDbInitInfo()
            Dim CUSTOMERDB As String = Me.f_userDbInitInfo.getName()
            Dim CUSTOMERDBUSER As String = Me.f_userDbInitInfo.getUserName()
            Dim CUSTOMERDBPASSWORD As String = Me.f_userDbInitInfo.getPassword()
            If Not (Me.addDbUser(CUSTOMERDB, CUSTOMERDBUSER, CUSTOMERDBPASSWORD)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_USER) & JR.str(CUSTOMERDBUSER), Me, Me.f_METHOD_ADD_USERS)
                Return False
            End If
            Dim INVENTORYDB As String = Me.f_inventoryDbInitInfo.getName()
            Dim INVENTORYDBUSER As String = Me.f_inventoryDbInitInfo.getUserName()
            Dim INVENTORYDBPASSWORD As String = Me.f_inventoryDbInitInfo.getPassword()
            If Not (Me.addDbUser(INVENTORYDB, INVENTORYDBUSER, INVENTORYDBPASSWORD)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_USER) & JR.str(INVENTORYDBUSER), Me, Me.f_METHOD_ADD_USERS)
                Return False
            End If
            Dim HISTORYDB As String = Me.f_historyDbInitInfo.getName()
            Dim HISTORYDBUSER As String = Me.f_historyDbInitInfo.getUserName()
            Dim HISTORYDBPASSWORD As String = Me.f_historyDbInitInfo.getPassword()
            If Not (Me.addDbUser(HISTORYDB, HISTORYDBUSER, HISTORYDBPASSWORD)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_USER) & JR.str(HISTORYDBUSER), Me, Me.f_METHOD_ADD_USERS)
                Return False
            End If
            Dim STATICPAGESDB As String = Me.f_staticpagesDbInitInfo.getName()
            Dim STATICPAGESDBUSER As String = Me.f_staticpagesDbInitInfo.getUserName()
            Dim STATICPAGESDBPASSWORD As String = Me.f_staticpagesDbInitInfo.getPassword()
            If Not (Me.addDbUser(STATICPAGESDB, STATICPAGESDBUSER, STATICPAGESDBPASSWORD)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_USER) & JR.str(STATICPAGESDBUSER), Me, Me.f_METHOD_ADD_USERS)
                Return False
            End If
            Dim LOGDB As String = Me.f_logDbInitInfo.getName()
            Dim LOGDBUSER As String = Me.f_logDbInitInfo.getUserName()
            Dim LOGDBPASSWORD As String = Me.f_logDbInitInfo.getPassword()
            If Not (Me.addDbUser(LOGDB, LOGDBUSER, LOGDBPASSWORD)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_USER) & JR.str(LOGDBUSER), Me, Me.f_METHOD_ADD_USERS)
                Return False
            End If
            Me.f_logUtil.putF(Me.f_commonStrings.f_END, Me, Me.f_METHOD_ADD_USERS)
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_METHOD_ADD_USERS, e)
            Return True
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addDatabases() As Object
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_METHOD_ADD_DATABASES)
            Me.f_userDbInitInfo = New UserDbInitInfo()
            Me.f_inventoryDbInitInfo = New InventoryDbInitInfo()
            Me.f_historyDbInitInfo = New HistoryDbInitInfo()
            Me.f_staticpagesDbInitInfo = New StaticPagesDbInitInfo()
            Me.f_logDbInitInfo = New LogDbInitInfo()
            Dim CUSTOMERDB As String = Me.f_userDbInitInfo.getName()
            If Not (Me.addDb(CUSTOMERDB)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_DATABASE) & JR.str(CUSTOMERDB), Me, Me.f_METHOD_ADD_DATABASES)
                Return False
            End If
            Dim INVENTORYDB As String = Me.f_inventoryDbInitInfo.getName()
            If Not (Me.addDb(INVENTORYDB)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_DATABASE) & JR.str(INVENTORYDB), Me, Me.f_METHOD_ADD_DATABASES)
                Return False
            End If
            Dim HISTORYDB As String = Me.f_historyDbInitInfo.getName()
            If Not (Me.addDb(HISTORYDB)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_DATABASE) & JR.str(HISTORYDB), Me, Me.f_METHOD_ADD_DATABASES)
                Return False
            End If
            Dim STATICPAGESDB As String = Me.f_staticpagesDbInitInfo.getName()
            If Not (Me.addDb(STATICPAGESDB)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_DATABASE) & JR.str(STATICPAGESDB), Me, Me.f_METHOD_ADD_DATABASES)
                Return False
            End If
            Dim LOGDB As String = Me.f_logDbInitInfo.getName()
            If Not (Me.addDb(LOGDB)) Then
                Me.f_logUtil.putF(JR.str(Me.f_UNABLE_TO_CREATE_DATABASE) & JR.str(LOGDB), Me, Me.f_METHOD_ADD_DATABASES)
                Return False
            End If
            Dim file_ As AbFile = FileFactory.getInstance().getInstance(Me.f_SQL_FILE)
            file_.createNewFile()
            Dim idOutData As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(file_)
            idOutData.writeBytes(JR.toString(Me.f_sqlCommandLog))
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_METHOD_ADD_DATABASES, e)
            Return True
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addTables() As Object
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_METHOD_ADD_TABLES)
            stringBuffer.append(UserEntityFactory.getInstance().createTable())
            stringBuffer.append(StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().createTable())
            stringBuffer.append(BillingAddressesEntityFactory.getInstance().getInstance(Me.f_stringUtil.f_EMPTY_STRING).createTable())
            stringBuffer.append(ShippingAddressesEntityFactory.getInstance().getInstance(Me.f_stringUtil.f_EMPTY_STRING).createTable())
            stringBuffer.append(PaymentEntityFactory.getInstance().getPaymentEntityInstance().createTable())
            stringBuffer.append(QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance().createTable())
            stringBuffer.append(OrderHistoryEntityFactory.getInstance().createTable())
            stringBuffer.append(OrderItemsEntityFactory.getInstance().createTable())
            stringBuffer.append(TransactionEntityFactory.getInstance().getTransactionEntityInstance().createTable())
            stringBuffer.append(TransactionResultEntityFactory.getInstance().getTransactionResultEntityInstance().createTable())
            stringBuffer.append(PaymentGatewayEntityFactory.getInstance().createTable())
            stringBuffer.append(InventoryEntityFactory.getInstance().getInventoryEntityInstance().createTable())
            stringBuffer.append(New InitInfoEntity().createTable())
            stringBuffer.append(LogTableEntityFactory.getInstance().getLogTableEntityInstance().createTable())
            stringBuffer.append(StaticPagesEntityFactory.getInstance().getStaticPagesEntityInstance().createTable())
            stringBuffer.append(TransformInfoEntityBuilder.getInstance().createTable())
            Me.f_logUtil.putF(JR.str(Me.f_ADD_TABLES_RESULTS_LABEL) & JR.str(JR.toString(stringBuffer)), Me, Me.f_METHOD_ADD_TABLES)
            Return True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_METHOD_ADD_TABLES, e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

