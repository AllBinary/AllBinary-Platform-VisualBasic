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
        Public Const f_INITFILENAME As String = "logConfig.xml"
        Public Shared f_PACKAGE As String
        Public Shared f_logConfigInfoList As BasicArrayList
        Public Shared f_hasRead As Boolean

        Shared Sub New()
            LoggingInitInfo.f_PACKAGE = PATH_GLOBALS.getInstance().f_INIT_PATH
            LoggingInitInfo.f_logConfigInfoList = Nothing
            LoggingInitInfo.f_hasRead = False
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getDoc() As Document
        Dim path As String = JR.str(URLGLOBALS.getWebappPath()) & JR.str(LoggingInitInfo.f_PACKAGE)
        Dim FILEABPATH As AbPath = New AbPath(path, LoggingInitInfo.f_INITFILENAME)
        Dim file_ As AbFile = AbFile.createAbFileFromAbPath(FILEABPATH)
        Dim document_ As Document = DomDocumentHelper.create(New AbFileLocalInputStream(file_))
        Return document_
        End Function
    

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
            Dim document_ As Document = LoggingInitInfo.getDoc()
            Dim logConfigsNodeList As NodeList = document_.getElementsByTagName(LogConfigsData.getInstance().f_NAME)
            Dim logConfigsNode As Node = logConfigsNodeList.item(0)
            Dim logConfigNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(LogConfigData.getInstance().f_NAME, logConfigsNode.getChildNodes())
            LoggingInitInfo.f_logConfigInfoList = New BasicArrayListD()
            Dim size As Integer = logConfigNodeVector.size()
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim node_ As Node = CType(logConfigNodeVector.[get](i), Node)
                Dim logConfigInfo As LogConfig = New LogConfig(node_)
                LoggingInitInfo.f_logConfigInfoList.add(logConfigInfo)
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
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
    

        Public Shared Overloads Sub [set](ByVal logConfigInfoVector As BasicArrayList)
        LoggingInitInfo.f_logConfigInfoList = logConfigInfoVector
        End Sub
    

        Public Shared Overloads Function [get]() As BasicArrayList
        LoggingInitInfo.updateIfNeeded()
        Return LoggingInitInfo.f_logConfigInfoList
        End Function
    

        Public Shared Overloads Function getTypeNameList() As BasicArrayList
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
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return allLogTypeVector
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
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return allLogTypeVector
        End Function
    

        Public Overridable Overloads Function getNumberOfLogConfigs() As Integer
        Return LoggingInitInfo.f_logConfigInfoList.size()
        End Function
    

        Public Overrides Function ToString() As String
        Try
            Dim document_ As Document = LoggingInitInfo.getDoc()
            Return XmlDocumentHelper.toString(document_)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Return "Error"
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

