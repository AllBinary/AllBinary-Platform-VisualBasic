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

    Public Class SqlConnectionPool
        Public f_logUtil As LogUtil
        Public f_stdUtil As StdUtil
        Public f_connectionHashMap As HashMap
        Public f_FIRST_NEW_CONNECTION_CREATED As String
        Public f_FIRST As String
        Public f_NEW_CONNECTION_FOR As String
        Public f_CREATED As String
        Public f_NUMBER_OF_SQL_CONNECTIONS_FOR As String
        Public f_NUMBER_OF_SQL_CONNECTION_VECTORS As String
        Public f_IS As String
        Public f_CONNECTION_ALLREADY_CLOSED As String
        Public f_METHOD_GET As String
        Public f_METHOD_ADD As String
        Public Shared f_instance As SqlConnectionPool

        Shared Sub New()
            SqlConnectionPool.f_instance = New SqlConnectionPool()
        End Sub

        Private Sub jfields_SqlConnectionPool()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_stdUtil = StdUtil.getInstance()
            Me.f_connectionHashMap = Nothing
            Me.f_FIRST_NEW_CONNECTION_CREATED = "First New Connection Created: "
            Me.f_FIRST = "First "
            Me.f_NEW_CONNECTION_FOR = "New Connection For "
            Me.f_CREATED = " Created"
            Me.f_NUMBER_OF_SQL_CONNECTIONS_FOR = "Number Of Sql Connections for: "
            Me.f_NUMBER_OF_SQL_CONNECTION_VECTORS = "Number Of Sql Connection Vectors: "
            Me.f_IS = " is "
            Me.f_CONNECTION_ALLREADY_CLOSED = "Connection AllReady Closed"
            Me.f_METHOD_GET = "get()"
            Me.f_METHOD_ADD = "add()"
        End Sub
    

        Public Shared Overloads Function getInstance() As SqlConnectionPool
        Return SqlConnectionPool.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SqlConnectionPool()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal url As String) As Connection
        If Me.f_connectionHashMap Is Nothing Then
            Me.f_connectionHashMap = Me.f_stdUtil.createHashMap()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
                Me.f_logUtil.putF(JR.str(Me.f_FIRST_NEW_CONNECTION_CREATED) & JR.str(url), Me, Me.f_METHOD_GET)
            End If
            Return DriverManager.getConnection(url)
        Else
            Dim connectionVector As BasicArrayList = CType(Me.f_connectionHashMap.[get](url), BasicArrayList)
            If connectionVector Is Nothing Then
                connectionVector = New BasicArrayListD()
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(Me.f_FIRST)
                    stringBuffer.append(Me.f_NEW_CONNECTION_FOR)
                    stringBuffer.append(url)
                    stringBuffer.append(Me.f_CREATED)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET)
                End If
                Return DriverManager.getConnection(url)
            ElseIf connectionVector.size() = 0 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_NEW_CONNECTION_FOR).append(url).append(Me.f_CREATED)), Me, Me.f_METHOD_GET)
                End If
                Return DriverManager.getConnection(url)
            Else
                Dim stringBuffer As StringMaker = New StringMaker()
                Dim size As Integer = connectionVector.size()
                If True Then
                Dim i As Integer = 0
                Do While i < size
                    Dim sqlConnection As Connection = CType(connectionVector.[get](i), Connection)
                    If Not (sqlConnection.isClosed()) Then
                        connectionVector.remove(sqlConnection)
                        Me.f_connectionHashMap.put(url, connectionVector)
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
                            stringBuffer.delete(0, stringBuffer.length())
                            stringBuffer.append(Me.f_NUMBER_OF_SQL_CONNECTIONS_FOR)
                            stringBuffer.append(url)
                            stringBuffer.append(Me.f_IS)
                            stringBuffer.appendint(connectionVector.size())
                            Me.f_logUtil.putF(JR.str(Me.f_NUMBER_OF_SQL_CONNECTION_VECTORS) & JR.str(Me.f_connectionHashMap.size()), Me, Me.f_METHOD_GET)
                            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET)
                        End If
                        Return CType(sqlConnection, Connection)
                    End If
                jcontinue1:
                    i += 1
                Loop
                End If
                jbreak1:
            End If
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_NEW_CONNECTION_FOR)
            stringBuffer.append(url)
            stringBuffer.append(Me.f_CREATED)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_GET)
        End If
        Return DriverManager.getConnection(url)
        End Function
    

        Public Overridable Overloads Sub add(ByVal url As String, ByVal sqlConnection As Connection)
        If Not (sqlConnection.isClosed()) Then
            Dim connectionVector As BasicArrayList = Nothing
            If Me.f_connectionHashMap Is Nothing Then
                Me.f_connectionHashMap = Me.f_stdUtil.createHashMap()
                connectionVector = New BasicArrayListD()
                connectionVector.add(sqlConnection)
            Else
                connectionVector = CType(Me.f_connectionHashMap.[get](url), BasicArrayList)
                If connectionVector Is Nothing Then
                    connectionVector = New BasicArrayListD()
                End If
                connectionVector.add(sqlConnection)
                Me.f_connectionHashMap.put(url, connectionVector)
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append(Me.f_NUMBER_OF_SQL_CONNECTIONS_FOR)
                stringBuffer.append(url)
                stringBuffer.append(Me.f_IS)
                stringBuffer.appendint(connectionVector.size())
                Me.f_logUtil.putF(JR.str(Me.f_NUMBER_OF_SQL_CONNECTION_VECTORS) & JR.str(Me.f_connectionHashMap.size()), Me, Me.f_METHOD_ADD)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD_ADD)
            End If
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGINGPOOL) Then
            Me.f_logUtil.putF(Me.f_CONNECTION_ALLREADY_CLOSED, Me, Me.f_METHOD_ADD)
        End If
        End Sub
    End Class

End Namespace

