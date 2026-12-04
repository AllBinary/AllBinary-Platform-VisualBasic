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

    Public Class FileFactory
        Public f_context As Context
        Public Shared f_SINGLETON As FileFactory

        Shared Sub New()
            FileFactory.f_SINGLETON = New FileFactory(ResourceUtil.getInstance().getContext())
        End Sub
    

        Public Sub New(ByVal context As Context)
        Me.f_context = context
        End Sub
    

        Public Shared Overloads Function getInstance() As FileFactory
        Return FileFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Function isFile(ByVal path As String) As Boolean
        Try
            Me.f_context.openFileInput(path)
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JFileNotFoundException Then
                Dim e As JFileNotFoundException = jt1
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getContext() As Context
        Return Me.f_context
        End Function
    

        Public Overridable Overloads Function getFile(ByVal filePath As String) As AbFile
        Return AbFile.createAbFileFromRawPath(filePath)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal file_ As AbFile, ByVal childFilePath As String) As AbFile
        Return AbFile.createAbFileWithChild(file_, childFilePath)
        End Function
    End Class

End Namespace

