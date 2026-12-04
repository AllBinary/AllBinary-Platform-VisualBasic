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

    Public Class PaymentGatewayHelper
        Inherits BasicTable
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_httpServletRequest As HttpServletRequest
        Public f_portion As Portion

        Private Sub jfields_PaymentGatewayHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_PaymentGatewayHelper()
        Try
            Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
            Me.f_httpServletRequest = CType(pageContext.getRequest(), HttpServletRequest)
            Me.f_portion = New Portion(hashMap)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PAYMENTERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function insert() As String
        Try
            Dim paymentGatewayInterface_ As PaymentGatewayInterface = New PaymentGatewayInterfaceFactory().getInstance(Me.f_httpServletRequest)
            paymentGatewayInterface_.setStoreName(Me.f_weblisketSession.getStoreName())
            PaymentGatewayEntityFactory.getInstance().add(paymentGatewayInterface_)
            Dim success As String = "Successfully Added New Payment Gateway"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "insert()")
            End If
            Return JR.str(success) & "<br/>"
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to add"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "add()", e)
            End If
            Return JR.str([error]) & "<br>" & "Exception: " & JR.str(e) & "<br>"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function update() As String
        Try
            Dim paymentGatewayInterface_ As PaymentGatewayInterface = New PaymentGatewayInterfaceFactory().getInstance(Me.f_httpServletRequest)
            paymentGatewayInterface_.setStoreName(Me.f_weblisketSession.getStoreName())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Gateway Name: ")
                stringBuffer.append(paymentGatewayInterface_.getName())
                stringBuffer.append(" HashMap=")
                stringBuffer.append(JR.toString(paymentGatewayInterface_.toHashMap(True)))
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "update()")
            End If
            PaymentGatewayEntityFactory.getInstance().update(paymentGatewayInterface_)
            Dim success As String = "Successfully Updated Payment Gateway information"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return JR.str(success) & "<br/>"
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to update payment gateway information"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return JR.str([error]) & "<br/>" & "Exception: " & JR.str(e) & "<br/>"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function delete() As String
        Try
            Dim paymentGatewayInterface_ As PaymentGatewayInterface = New PaymentGatewayInterfaceFactory().getInstance(Me.f_httpServletRequest)
            paymentGatewayInterface_.setStoreName(Me.f_weblisketSession.getStoreName())
            Dim storeName As String = paymentGatewayInterface_.getStoreName()
            Dim gatewayName As String = paymentGatewayInterface_.getName()
            PaymentGatewayEntityFactory.getInstance().remove(storeName, BasicPaymentTypeUtil.getInstance().[get](gatewayName))
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Successfully Removed payment gateway where store name=")
            stringBuffer.append(storeName)
            stringBuffer.append(" and gateway name=")
            stringBuffer.append(gatewayName)
            Dim success As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return JR.str(success) & "<br/>"
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to remove payment gateway from table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "remove()", e)
            End If
            Return JR.str([error]) & "<br/>" & "Exception: " & JR.str(e) & "<br>"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function drop() As String
        Try
            Dim success As String = PaymentGatewayEntityFactory.getInstance().dropTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, Me.f_commonStrings.f_DROP)
            End If
            Return success
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to drop payment transaction result table"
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
            Dim success As String = PaymentGatewayEntityFactory.getInstance().createTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "create()")
            End If
            Return success
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to create payment transaction result table"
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
            Dim result As String = AbSqlTableUtil.getInstance().restoreTable(PaymentGatewayEntityFactory.getInstance(), Me.f_portion)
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
            Dim success As String = "Restore Successful"
            Dim result As String = AbSqlTableUtil.getInstance().backupTable(PaymentGatewayEntityFactory.getInstance())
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
    End Class

End Namespace

