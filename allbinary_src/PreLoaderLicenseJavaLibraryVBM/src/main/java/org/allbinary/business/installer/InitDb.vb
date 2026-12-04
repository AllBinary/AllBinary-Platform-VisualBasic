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

    Public Class InitDb
        Public f_anyType As Object
        Public f_METHOD_CALL_GET_HOST_NAME As String
        Public f_METHOD_CALL_ADD_USERS As String
        Public f_METHOD_CALL_ADD_DATABASES As String
        Public f_METHOD_CALL_ADD_TABLES As String
        Public f_METHOD_CALL_TEMP_MAIN_PATH As String
        Public f_METHOD_CALL_MAIN_PATH As String

        Private Sub jfields_InitDb()
            Me.f_METHOD_CALL_GET_HOST_NAME = "getHostName"
            Me.f_METHOD_CALL_ADD_USERS = "addUsers"
            Me.f_METHOD_CALL_ADD_DATABASES = "addDatabases"
            Me.f_METHOD_CALL_ADD_TABLES = "addTables"
            Me.f_METHOD_CALL_TEMP_MAIN_PATH = "useTemporaryMainPath"
            Me.f_METHOD_CALL_MAIN_PATH = "useNormalMainPath"
        End Sub
    

        Public Sub New()
            Me.jfields_InitDb()
        End Sub
    

        Public Sub New(ByVal dbConnectionInfo_ As DbConnectionInfo)
            Me.jfields_InitDb()
        End Sub
    

        Public Overridable Overloads Sub setHelper(ByVal anyType As Object)
        Me.f_anyType = anyType
        End Sub
    

        Public Overridable Overloads Function getHelper() As Object
        Return Me.f_anyType
        End Function
    

        Public Overloads Function getHostName() As String
        Try
            Dim dynamicClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = dynamicClass.getMethod(Me.f_METHOD_CALL_GET_HOST_NAME, Nothing)
            Dim result As String = CType(method_.invoke(Me.f_anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addUsers() As Boolean
        Try
            Dim dynamicClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = dynamicClass.getMethod(Me.f_METHOD_CALL_ADD_USERS, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.f_anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addDatabases() As Boolean
        Try
            Dim dynamicClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = dynamicClass.getMethod(Me.f_METHOD_CALL_ADD_DATABASES, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.f_anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function addTables() As Boolean
        Try
            Dim dynamicClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = dynamicClass.getMethod(Me.f_METHOD_CALL_ADD_TABLES, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.f_anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function useTemporaryMainPath() As Boolean
        Try
            Dim dynamicClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = dynamicClass.getMethod(Me.f_METHOD_CALL_TEMP_MAIN_PATH, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.f_anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function useNormalMainPath() As Boolean
        Try
            Dim dynamicClass As String = JR.getClass(Me.f_anyType)
            Dim method_ As Method = dynamicClass.getMethod(Me.f_METHOD_CALL_MAIN_PATH, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.f_anyType, Nothing))
            Return JR.booleanValue(result)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

