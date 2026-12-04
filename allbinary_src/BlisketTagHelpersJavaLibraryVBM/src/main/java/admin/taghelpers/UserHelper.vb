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

    Public Class UserHelper
        Inherits Table
        Public f_logUtil As LogUtil
        Public f_hashMap As HashMap
        Public f_pageContext As PageContext
        Public f_request As HttpServletRequest
        Public f_path As String
        Public f_portion As Portion

        Private Sub jfields_UserHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_UserHelper()
        Me.f_hashMap = hashMap
        Me.f_pageContext = pageContext
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_path = JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        Me.f_portion = New Portion(hashMap)
        End Sub
    

        Public Overloads Overrides Function delete() As String
        Try
            Dim requestHashMap As HashMap = New RequestParams(Me.f_request).toHashMap()
            Dim userName_ As UserName = New UserName(requestHashMap)
            UserEntityFactory.getInstance().deleteWhere(UserData.f_USERNAME, userName_.[get]())
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Successfully Removed the user with ")
            stringBuffer.append(UserData.f_USERNAME)
            stringBuffer.append("=")
            stringBuffer.append(userName_.[get]())
            stringBuffer.append(" from to the user table")
            Dim success As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to remove user with " & JR.str(UserData.f_USERNAME) & " from User table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim userInterface_ As UserInterface = NewUserFactory.getInstance(Me.f_request, Me.f_hashMap)
            Dim enable As String = CType(Me.f_hashMap.[get](EntryData.getInstance().f_ENABLE), String)
            If Not (StringValidationUtil.getInstance().isEmpty(enable)) Then
                userInterface_.setEnable(enable)
            End If
            Dim values As BasicArrayList = userInterface_.toVector()
            UserEntityFactory.getInstance().insert(values)
            Dim success As String = "New User Successfully added to the Users Table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "add()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to add User"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "add()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Dim user As UserInterface = NewUserFactory.getInstance(Me.f_request, Me.f_hashMap)
            Dim values As HashMap = user.toHashMap()
            UserEntityFactory.getInstance().update(user.getUserName(), values)
            Dim success As String = "New User Successfully added to the Users Table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to add User"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function drop() As String
        Try
            Dim success As String = UserEntityFactory.getInstance().dropTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF(success, Me, Me.f_commonStrings.f_DROP)
            End If
            Return success
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to drop user table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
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
            Dim success As String = UserEntityFactory.getInstance().createTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF(success, Me, "create()")
            End If
            Return success
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to create user table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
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
            Dim result As String = AbSqlTableUtil.getInstance().restoreTable(UserEntityFactory.getInstance(), Me.f_portion)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "restore()")
            End If
            Return result
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim [error] As String = "Failed to restore backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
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
            Dim result As String = AbSqlTableUtil.getInstance().backupTable(UserEntityFactory.getInstance())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF(success, Me, "backup()")
            End If
            Return result
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Dim [error] As String = "Failed to make backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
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

