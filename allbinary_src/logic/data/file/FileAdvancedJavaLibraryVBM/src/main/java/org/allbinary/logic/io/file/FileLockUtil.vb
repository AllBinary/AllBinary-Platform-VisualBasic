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

    Public Class FileLockUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As FileLockUtil

        Shared Sub New()
            FileLockUtil.f_instance = New FileLockUtil()
        End Sub

        Private Sub jfields_FileLockUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As FileLockUtil
        Return FileLockUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FileLockUtil()
        End Sub
    

        Public Overridable Overloads Function getAll(ByVal vector_ As BasicArrayList, ByVal isReturnOnFailure As Boolean) As BasicArrayList
        Dim fileLockVector As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim file_ As AbFile = CType(vector_.[get](index), AbFile)
            Dim fileLock As FileLock = Me.getLock(file_)
            If fileLock IsNot Nothing Then
                Me.f_logUtil.putF("File Lock Obtained: " & JR.str(file_.getAbsolutePath()), Me, "getAll")
                fileLockVector.add(fileLock)
            ElseIf isReturnOnFailure Then
                Me.f_logUtil.putF("Total Locks Obtained: " & JR.str(fileLockVector.size()), Me, "getAll")
                Return fileLockVector
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_logUtil.putF("Total Locks Obtained: " & JR.str(fileLockVector.size()), Me, "getAll")
        Return fileLockVector
        End Function
    

        Public Overridable Overloads Function getAllPossible(ByVal vector_ As BasicArrayList) As BasicArrayList
        Return Me.getAll(vector_, False)
        End Function
    

        Public Overridable Overloads Function getAllOrNone(ByVal vector_ As BasicArrayList) As BasicArrayList
        Dim fileLockVector As BasicArrayList = Me.getAll(vector_, True)
        If vector_.size() <> fileLockVector.size() Then
            Return New BasicArrayListD()
        Else
            Return fileLockVector
        End If
        End Function
    

        Public Overridable Overloads Function getLock(ByVal file_ As AbFile) As FileLock
        Try
            Return Me.getLock(AbFileOutputStream.createFromAbFileAppend(file_, True))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Exception returns null", Me, "getLock", e)
            Return Nothing
            Else
                Throw
            End If
        Finally
        End Try
        End Function
    

        Public Overridable Overloads Function getLock(ByVal fileOutputStream As AbFileOutputStream) As FileLock
        Try
            Dim fileLock As FileLock = Me.getLock(fileOutputStream.getChannel())
            Return fileLock
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put("Exception returns null", Me, "getLock", e)
            Return Nothing
            Else
                Throw
            End If
        Finally
            Me.f_logUtil.putF("Finally - Closing FileOutputStream", Me, "getLock")
            StreamUtil.getInstance().close(fileOutputStream)
        End Try
        End Function
    

        Public Overridable Overloads Function getLock(ByVal fileChannel As FileChannel) As FileLock
        Try
            Dim fileLock As FileLock = fileChannel.tryLock()
            Return fileLock
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put("Exception returns null", Me, "getLock", e)
            Return Nothing
            Else
                Throw
            End If
        Finally
            Me.f_logUtil.putF("Finally - Closing FileChannel", Me, "getLock")
            fileChannel.close()
        End Try
        End Function
    End Class

End Namespace

