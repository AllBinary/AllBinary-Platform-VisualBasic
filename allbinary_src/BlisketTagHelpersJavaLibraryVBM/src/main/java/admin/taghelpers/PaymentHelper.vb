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

    Public Class PaymentHelper
        Inherits Table
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_request As HttpServletRequest
        Public f_value As String
        Public f_portion As Portion

        Private Sub jfields_PaymentHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_PaymentHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_portion = New Portion(hashMap)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_value = Me.f_request.getParameter("VALUE")
        End Sub
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim success As String = "Successfully Added Payment"
            Dim paymentEntity_ As PaymentEntity = PaymentEntityFactory.getInstance().getPaymentEntityInstance()
            Dim paymentInterface_ As PaymentInterface = PaymentFactory.getInstance(Me.f_request)
            paymentEntity_.add(Me.f_weblisketSession.getUserName(), paymentInterface_)
            paymentEntity_.setDefault(Me.f_weblisketSession.getUserName(), JR.boxInteger(paymentEntity_.getLastId(Me.f_weblisketSession.getUserName())))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "addPayment()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to add Payment"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "addPayment()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [select]() As String
        Try
            Dim success As String = "Successfully Selected Payment"
            Dim paymentEntity_ As PaymentEntity = PaymentEntityFactory.getInstance().getPaymentEntityInstance()
            paymentEntity_.setDefault(Me.f_weblisketSession.getUserName(), JR.boxInteger(Me.f_value))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "selectPayment()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to select Payment"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "selectPayment()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function delete() As String
        Try
            Dim success As String = "Successfully Removed Payment"
            Dim paymentEntity_ As PaymentEntity = PaymentEntityFactory.getInstance().getPaymentEntityInstance()
            paymentEntity_.remove(Me.f_weblisketSession.getUserName(), JR.boxInteger(Me.f_value))
            Dim paymentInterface_ As PaymentInterface = paymentEntity_.getDefault(Me.f_weblisketSession.getUserName())
            If paymentInterface_ Is Nothing Then
                paymentEntity_.setDefault(Me.f_weblisketSession.getUserName(), JR.boxInteger(paymentEntity_.getLastId(Me.f_weblisketSession.getUserName())))
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "removePayment()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to remove Payment"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "removePayment()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function drop() As String
        Try
            Dim paymentEntity_ As PaymentEntity = PaymentEntityFactory.getInstance().getPaymentEntityInstance()
            Dim success As String = paymentEntity_.dropTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, Me.f_commonStrings.f_DROP)
            End If
            Return success
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to drop Admin table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_DROP, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function create() As String
        Try
            Dim paymentEntity_ As PaymentEntity = PaymentEntityFactory.getInstance().getPaymentEntityInstance()
            Dim success As String = paymentEntity_.createTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "create()")
            End If
            Return success
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to create user table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "create()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function restore() As String
        Try
            Dim success As String = "Restore Successful"
            Dim result As String = AbSqlTableUtil.getInstance().restoreTable(PaymentEntityFactory.getInstance().getPaymentEntityInstance(), Me.f_portion)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "restore()")
            End If
            Return result
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim [error] As String = "Failed to restore backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "restore()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function backup() As String
        Try
            Dim success As String = "Backup Successful"
            Dim result As String = AbSqlTableUtil.getInstance().backupTable(PaymentEntityFactory.getInstance().getPaymentEntityInstance())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "backup()")
            End If
            Return result
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Dim [error] As String = "Failed to make backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backup()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Return Me.f_commonStrings.f_NOT_IMPLEMENTED
        End Function
    End Class

End Namespace

