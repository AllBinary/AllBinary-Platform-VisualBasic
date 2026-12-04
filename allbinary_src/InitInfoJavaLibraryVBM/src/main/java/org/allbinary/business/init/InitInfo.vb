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

    Public Class InitInfo
        Public f_TESTING_u7 As String
        Public f_MAINPATH_u8 As String
        Public f_TESTHTMLPATH_u12 As String
        Public f_testing_u0 As String
        Public f_mainPath_u1 As AbPath
        Public f_testHtmlPath_u2 As AbPath
        Public f_hasRead As Boolean
        Public Shared f_instance As InitInfo

        Shared Sub New()
            InitInfo.f_instance = New InitInfo()
        End Sub

        Private Sub jfields_InitInfo()
            Me.f_TESTING_u7 = "TESTING"
            Me.f_MAINPATH_u8 = "MAINPATH"
            Me.f_TESTHTMLPATH_u12 = "TESTHTMLPATH"
            Me.f_testing_u0 = Nothing
            Me.f_mainPath_u1 = Nothing
            Me.f_testHtmlPath_u2 = Nothing
            Me.f_hasRead = False
        End Sub
    

        Public Shared Overloads Function getInstance() As InitInfo
        Return InitInfo.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_InitInfo()
        End Sub
    

        Public Overridable Overloads Sub [set]()
        Try
            Dim initInfoEntity_ As InitInfoEntity = New InitInfoEntity()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                PreLogUtil.put("created entity", "InitInfo", "set()")
            End If
            If Not (initInfoEntity_.[is]()) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    PreLogUtil.put("adding", "InitInfo", "set()")
                End If
                initInfoEntity_.add()
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADER) Then
                    PreLogUtil.put("update", "InitInfo", "set()")
                End If
                initInfoEntity_.update()
            End If
            Me.f_hasRead = False
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("error", "InitInfo", "set()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal hashMap As HashMap)
        Try
            Me.f_testing_u0 = CType(hashMap.[get](Me.f_TESTING_u7), String)
            Me.f_mainPath_u1 = New AbPath(CType(hashMap.[get](Me.f_MAINPATH_u8), String), StringUtil.getInstance().f_EMPTY_STRING)
            Me.f_testHtmlPath_u2 = New AbPath(CType(hashMap.[get](Me.f_TESTHTMLPATH_u12), String), StringUtil.getInstance().f_EMPTY_STRING)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("error", "InitInfo", "set()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub [get]()
        Try
            Me.f_testing_u0 = Nothing
            Me.f_mainPath_u1 = Nothing
            Me.f_testHtmlPath_u2 = Nothing
            Dim initInfoEntity_ As InitInfoEntity = New InitInfoEntity()
            initInfoEntity_.[get]()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("error", "InitInfo", "set()", e)
            End If
            Return
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setHasRead(ByVal value As Boolean)
        Me.f_hasRead = value
        End Sub
    

        Public Overloads Sub updateIfNeeded()
        Try
            If Not (Me.f_hasRead) Then
                Me.f_hasRead = True
                Me.[get]()
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("error", "InitInfo", "updateIfNeeded()", e)
            End If
            Return
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function isTesting() As Boolean
        Try
            Me.updateIfNeeded()
            Return BooleanUtil.getInstance().getFromString(Me.f_testing_u0)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                PreLogUtil.putOE("error", "InitInfo", "updateIfNeeded()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getTesting() As String
        Me.updateIfNeeded()
        Return Me.f_testing_u0
        End Function
    

        Public Overridable Overloads Function getTestHtmlPath() As String
        Me.updateIfNeeded()
        If Me.f_testHtmlPath_u2 IsNot Nothing Then
            Return JR.toString(Me.f_testHtmlPath_u2)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function getMainPath() As String
        Me.updateIfNeeded()
        If Me.f_mainPath_u1 IsNot Nothing Then
            Return JR.toString(Me.f_mainPath_u1)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Sub setTesting(ByVal value As String)
        Me.f_testing_u0 = value
        End Sub
    

        Public Overridable Overloads Sub setTestHtmlPath(ByVal value As AbPath)
        Me.f_testHtmlPath_u2 = value
        End Sub
    

        Public Overridable Overloads Sub setMainPath(ByVal value As AbPath)
        Me.f_mainPath_u1 = value
        End Sub
    

        Public Overridable Overloads Function isMainPathValid(ByVal abPath_ As AbPath) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function isTestHtmlPathValid(ByVal abPath_ As AbPath) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function isTestingValid(ByVal testing As String) As Boolean
        Return BooleanUtil.getInstance().isStringBoolean(testing)
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(Me.f_TESTING_u7, Me.getTesting())
        hashMap.put(Me.f_MAINPATH_u8, Me.getMainPath())
        hashMap.put(Me.f_TESTHTMLPATH_u12, Me.getTestHtmlPath())
        Return hashMap
        End Function
    End Class

End Namespace

