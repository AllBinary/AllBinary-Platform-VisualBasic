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

    Public Class InitInfoEntity
        Inherits InitSql
        Public f_NAME As String
        Public f_NOTHING As String
        Public f_tableName As String
        Public f_tableData As String
        Public f_NOT_IN_DB As String
        Public f_METHOD_GET As String
        Public f_METHOD_IS As String
        Public f_METHOD_ADD As String
        Public f_CREATED_SUCCESS As String
        Public f_FAILED_TO_CREATE As String

        Private Sub jfields_InitInfoEntity()
            Me.f_NAME = "InitInfoEntity"
            Me.f_NOTHING = "NOTHING"
            Me.f_tableName = "initdata"
            Me.f_NOT_IN_DB = "Not In DB"
            Me.f_METHOD_GET = "get()"
            Me.f_METHOD_IS = "is()"
            Me.f_METHOD_ADD = "add()"
            Me.f_CREATED_SUCCESS = " Created Successfully"
            Me.f_FAILED_TO_CREATE = "Failed to create "
        End Sub
    

        Public Sub New()
            MyBase.New(New UserDbInitInfo())
            Me.jfields_InitInfoEntity()
        
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_sqlStrings.f_CREATE_TABLE)
        stringBuffer.append(Me.f_tableName)
        stringBuffer.append(Me.f_sqlStrings.f_START)
        stringBuffer.append(Me.f_NOTHING)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(InitInfo.getInstance().f_TESTING_u7)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(InitInfo.getInstance().f_TESTHTMLPATH_u12)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(InitInfo.getInstance().f_MAINPATH_u8)
        stringBuffer.append(Me.f_sqlTypeStrings.f_MAX_CHAR_COLUMN_NOT_NULL)
        stringBuffer.append(Me.f_sqlStrings.f_PRIMARY_KEY)
        stringBuffer.append(Me.f_NOTHING)
        stringBuffer.append(Me.f_sqlStrings.f_END)
        Me.f_tableData = JR.toString(stringBuffer)
        Me.setTable(Me.f_tableName)
        End Sub
    

        Public Overridable Overloads Function [get]() As Boolean
        Try
            Dim keyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            keyAndValue.put(Me.f_NOTHING, Me.f_NOTHING)
            Dim hashMap As HashMap = Me.getRow(keyAndValue)
            If hashMap IsNot Nothing Then
                InitInfo.getInstance().[set](hashMap)
                Return True
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    PreLogUtil.put(Me.f_NOT_IN_DB, Me.f_NAME, Me.f_METHOD_GET)
                End If
                Return False
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_NAME, Me.f_METHOD_GET, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [is]() As Boolean
        Try
            Dim keyAndValue As HashMap = StdUtil.getInstance().createHashMap()
            keyAndValue.put(Me.f_NOTHING, Me.f_NOTHING)
            Dim hashMap As HashMap = Me.getRow(keyAndValue)
            If hashMap IsNot Nothing Then
                Return True
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    PreLogUtil.put(Me.f_NOT_IN_DB, Me.f_NAME, Me.f_METHOD_IS)
                End If
                Return False
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_NAME, Me.f_METHOD_IS, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub update()
        Me.updateWhere(Me.f_NOTHING, Me.f_NOTHING, InitInfo.getInstance().toHashMap())
        End Sub
    

        Public Overridable Overloads Sub add()
        Try
            Dim values As BasicArrayList = New BasicArrayListD()
            values.add(Me.f_NOTHING)
            values.add(InitInfo.getInstance().getTesting())
            values.add(InitInfo.getInstance().getTestHtmlPath())
            values.add(InitInfo.getInstance().getMainPath())
            Me.insert(values)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE(Me.f_commonStrings.f_EXCEPTION, Me.f_NAME, Me.f_METHOD_ADD, e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function createTable() As String
        If MyBase.createTable(Me.f_tableData) Then
            Return JR.str(Me.f_tableName) & JR.str(Me.f_CREATED_SUCCESS)
        Else
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_FAILED_TO_CREATE)
            stringBuffer.append(Me.f_tableData)
            stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
            Return JR.toString(stringBuffer)
        End If
        End Function
    End Class

End Namespace

