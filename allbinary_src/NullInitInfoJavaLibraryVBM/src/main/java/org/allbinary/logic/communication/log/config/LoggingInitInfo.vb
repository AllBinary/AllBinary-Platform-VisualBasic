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

    Public Class LoggingInitInfo
        Public Shared f_logConfigInfoList As BasicArrayList
        Public Shared f_hasRead As Boolean

        Shared Sub New()
            LoggingInitInfo.f_logConfigInfoList = Nothing
            LoggingInitInfo.f_hasRead = False
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub write()
        Try
            LoggingInitInfo.f_hasRead = False
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub read()
        Try
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Sub setHasRead(ByVal value As Boolean)
        LoggingInitInfo.f_hasRead = value
        End Sub
    

        Public Shared Overloads Sub updateIfNeeded()
        If Not (LoggingInitInfo.f_hasRead) Then
            LoggingInitInfo.read()
            LoggingInitInfo.f_hasRead = True
            If LoggingInitInfo.f_logConfigInfoList Is Nothing Then
                Throw JR.toThrow(New JException("Read Failed"))
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function isValid() As Boolean
        Try
            Return True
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
    

        Public Shared Overloads Sub [set](ByVal logConfigInfoList As BasicArrayList)
        LoggingInitInfo.f_logConfigInfoList = logConfigInfoList
        End Sub
    

        Public Shared Overloads Function [get]() As BasicArrayList
        LoggingInitInfo.updateIfNeeded()
        Return LoggingInitInfo.f_logConfigInfoList
        End Function
    

        Public Shared Overloads Function getTypeList() As BasicArrayList
        LoggingInitInfo.updateIfNeeded()
        Dim allLogTypeVector As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = LoggingInitInfo.f_logConfigInfoList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim logConfigInfo As LogConfig = CType(LoggingInitInfo.f_logConfigInfoList.f_objectArray(index), LogConfig)
            Dim logTypeVector As BasicArrayList = logConfigInfo.getTypeVector()
            If logConfigInfo.isEnabled() Then
                allLogTypeVector.addAllList(logTypeVector)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return allLogTypeVector
        End Function
    

        Public Overridable Overloads Function getNumberOfLogConfigs() As Integer
        Return LoggingInitInfo.f_logConfigInfoList.size()
        End Function
    

        Public Overrides Function ToString() As String
        Try
            Return Nothing
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Return "Error"
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

