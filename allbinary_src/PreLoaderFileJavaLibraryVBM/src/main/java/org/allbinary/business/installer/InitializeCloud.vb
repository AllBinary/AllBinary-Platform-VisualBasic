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

    Public Class InitializeCloud
        Public f_logUtil As LogUtil
        Public Const f_CLOUD As String = "cloud/"
        Public Const f_CLOUD_UPDATE As String = "cloudupdate/"

        Private Sub jfields_InitializeCloud()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InitializeCloud()
        End Sub
    

        Public Overridable Overloads Function initialize(ByVal cloud As String, ByVal overwriteNewer As Boolean, ByVal overwriteAll As Boolean, ByVal current As Integer, ByVal total As Integer) As Boolean
        Try
            If AbIOSystem.getInstance().isType("com.vobject.appengine.java.io") Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append(URLGLOBALS.getWebappPath())
                stringBuffer.append(cloud)
                stringBuffer.append(PATH_GLOBALS.getInstance().f_DATA_PATH)
                Dim path As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append(URLGLOBALS.getWebappPath())
                Dim realPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
                Dim file_ As AbFile = AbFile.createAbFileFromAbPath(path)
                Dim fileBasicArrayList As BasicArrayList = Directory.getInstance().search(file_, True)
                Dim size As Integer = fileBasicArrayList.size()
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append("Searched: ")
                stringBuffer.append(path.toFileSystemString())
                stringBuffer.append(" BasicArrayList: ")
                stringBuffer.appendint(size)
                Dim portion As Integer = (size \ total) + 1
                Dim start As Integer = portion * current
                Dim [end] As Integer = start + portion
                If [end] > size Then
                    [end] = size
                End If
                stringBuffer.append(" Section: ")
                stringBuffer.appendint(start)
                stringBuffer.append(" - ")
                stringBuffer.appendint([end])
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "initialize()")
                Dim nextFile As AbFile = Nothing
                If True Then
                Dim index As Integer = start
                Do While index < [end]
                    nextFile = CType(fileBasicArrayList.[get](index), AbFile)
                    If nextFile.isDirectory() Then
                    Else
                        FileUtil.getInstance().copyToCloud(nextFile, path, realPath, cloud, overwriteNewer, overwriteAll)
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
                Me.f_logUtil.putF("Copied Files To Cloud", Me, "initialize()")
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Unable to copy installer files into cloud", Me, "initialize()", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

