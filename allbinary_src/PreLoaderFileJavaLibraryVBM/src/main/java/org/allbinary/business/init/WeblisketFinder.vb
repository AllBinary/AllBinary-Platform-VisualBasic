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

    Public Class WeblisketFinder
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_subDirectory As SubDirectory
        Public Shared f_instance As WeblisketFinder
        Public Const f_KEY As String = "installerdata.dat"

        Shared Sub New()
            WeblisketFinder.f_instance = New WeblisketFinder()
        End Sub

        Private Sub jfields_WeblisketFinder()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_subDirectory = SubDirectory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As WeblisketFinder
        Return WeblisketFinder.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_WeblisketFinder()
        End Sub
    

        Public Overridable Overloads Function findAll(ByVal path As String) As BasicArrayList
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "findAll")
            Return Me.f_subDirectory.search(WeblisketFinder.f_KEY, AbFile.createAbFile(path))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "findAll", e)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "findAll", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstallationPath(ByVal file_ As AbFile) As String
        Try
            Dim filePath As String = file_.getPath()
            Dim [end] As Integer = JString.indexOf(filePath, WeblisketFinder.f_KEY)
            If [end] < 0 Then
                Return Nothing
            End If
            Return JString.substring(filePath, 0, [end])
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRELOADERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstallationPath", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Sub main(ByVal args As String())
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim vector_ As BasicArrayList = WeblisketFinder.getInstance().findAll(stringUtil_.f_EMPTY_STRING)
        JSystem.f_out.println(vector_.size())
        End Sub
    End Class

End Namespace

