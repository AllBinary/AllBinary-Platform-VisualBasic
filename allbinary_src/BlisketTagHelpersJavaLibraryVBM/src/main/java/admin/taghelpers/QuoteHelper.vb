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

    Public Class QuoteHelper
        Inherits BasicTable
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_portion As Portion

        Private Sub jfields_QuoteHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_QuoteHelper()
        Dim storeName As String = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        Else
            Me.f_storeFrontInterface = New StoreFront()
        End If
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_portion = New Portion(hashMap)
        End Sub
    

        Public Overloads Sub emailUser(ByVal quoteRequest_ As QuoteRequest)
        Dim user As UserInterface = UserEntityFactory.getInstance().getUser(quoteRequest_.getUserName())
        Dim userEmailSubject As String = "Quote Request Receipt"
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("This is just a verification email. ")
        stringBuffer.append("We usually respond to quote request within 24 hours.")
        stringBuffer.append(("" & ChrW(10) & "" & ChrW(10) & "Thank You For Your Business."))
        Dim userEmailTextBody As String = JR.toString(stringBuffer)
        Dim basicEmailInfo_ As BasicEmailInfo = CType(New StoreEmailInfo(Me.f_storeFrontInterface, userEmailSubject, userEmailTextBody), BasicEmailInfo)
        Dim emailInfo_ As EmailInfo = New EmailInfo(basicEmailInfo_)
        Dim userEmailEventHandler_ As UserEmailEventHandler = UserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_QUOTEREQUEST, user)
        userEmailEventHandler_.receiveEmailInfo(UserEmailEventNameData.f_QUOTEREQUEST, emailInfo_)
        End Sub
    

        Public Overloads Sub emailAdmins(ByVal quoteRequest_ As QuoteRequest)
        Dim adminEmailSubject As String = "Quote Request"
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("" & ChrW(10) & "UserName: "))
        stringBuffer.append(quoteRequest_.getUserName())
        stringBuffer.append(("" & ChrW(10) & "Project Info: " & ChrW(10) & ""))
        stringBuffer.append(quoteRequest_.getProjectInfo())
        stringBuffer.append(("" & ChrW(10) & "User Comments: " & ChrW(10) & ""))
        stringBuffer.append(quoteRequest_.getUserComments())
        stringBuffer.append(("" & ChrW(10) & "Budget: " & ChrW(10) & ""))
        stringBuffer.append(quoteRequest_.getBudget())
        stringBuffer.append(("" & ChrW(10) & "Time Frame: " & ChrW(10) & ""))
        stringBuffer.append(quoteRequest_.getTimeFrame())
        stringBuffer.append(("" & ChrW(10) & "Comments: " & ChrW(10) & ""))
        stringBuffer.append(quoteRequest_.getComments())
        Dim adminEmailTextBody As String = JR.toString(stringBuffer)
        Dim basicEmailInfo_ As BasicEmailInfo = CType(New StoreEmailInfo(Me.f_storeFrontInterface, adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
        Dim emailInfo_ As EmailInfo = New EmailInfo(basicEmailInfo_)
        Dim storeAdminUserEmailEventHandler As UserEmailEventHandler = AdminUserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_QUOTEREQUEST)
        Dim adminUserEmailEventHandler As UserEmailEventHandler = StoreAdminUserEmailEventHandlerSingletons.getInstance().getInstance(UserEmailEventNameData.f_QUOTEREQUEST, Me.f_abeClientInformation, Me.f_storeFrontInterface)
        storeAdminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_QUOTEREQUEST, emailInfo_)
        adminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_QUOTEREQUEST, emailInfo_)
        End Sub
    

        Public Overridable Overloads Function email() As String
        Try
            Dim quoteRequestEntity_ As QuoteRequestEntity = QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance()
            Dim userName As String = Me.f_weblisketSession.getUserName()
            Dim vector As BasicArrayList = quoteRequestEntity_.getIds(userName)
            Dim id_ As Integer = 0
            Dim size As Integer = vector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim nextId As Integer = JR.intValue((CObj(vector.[get](index))))
                If id_ < nextId Then
                    id_ = nextId
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Dim quoteRequest_ As QuoteRequest = quoteRequestEntity_.[get](userName, id_)
            If quoteRequest_ IsNot Nothing Then
                Me.emailUser(quoteRequest_)
                Me.emailAdmins(quoteRequest_)
                Return "Thank You For Your Business.<p/>"
            Else
                Throw JR.toThrow(New JException("No Quote Request"))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "email", e)
            End If
            Return "Thank You For Your Business.<p>"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function drop() As String
        Try
            Dim success As String = QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance().dropTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, Me.f_commonStrings.f_DROP)
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to drop QuoteRequest table"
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
            Dim success As String = QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance().createTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "create()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to create new QuoteRequest table"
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
            Dim result As String = AbSqlTableUtil.getInstance().restoreTable(QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance(), Me.f_portion)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "restore()")
            End If
            Return result
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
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
            Dim result As String = AbSqlTableUtil.getInstance().backupTable(QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "backup()")
            End If
            Return result
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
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

