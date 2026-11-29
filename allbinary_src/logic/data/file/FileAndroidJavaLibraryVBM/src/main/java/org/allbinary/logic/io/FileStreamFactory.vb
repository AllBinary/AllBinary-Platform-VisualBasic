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

    Public Class FileStreamFactory
        Public f_context As Object
        Public Shared f_SINGLETON As Object

        Shared Sub New()
            FileStreamFactory.f_SINGLETON = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As FileStreamFactory
        If JR.same(FileStreamFactory.f_SINGLETON, NullUtil.getInstance().f_NULL_OBJECT) Then
            FileStreamFactory.f_SINGLETON = New FileStreamFactory(ResourceUtil.getInstance().getContext())
        End If
        Return CType(FileStreamFactory.f_SINGLETON, FileStreamFactory)
        End Function
    

        Public Sub New(ByVal context As Context)
        Me.f_context = context
        End Sub
    

        Public Overridable Overloads Function getFileInputStreamInstance(ByVal path As String, ByVal fileName As String) As AbFileInputStream
        Return New AbFileInputStream(Me.getContext().openFileInput(fileName))
        End Function
    

        Public Overridable Overloads Function getFileOutputStreamInstance(ByVal path As String, ByVal fileName As String) As AbFileOutputStream
        Dim context As Context = Me.getContext()
        context.deleteFile(fileName)
        Return New AbFileOutputStream(context.openFileOutput(fileName, 0))
        End Function
    

        Public Overridable Overloads Sub delete(ByVal path As String, ByVal fileName As String)
        Me.getContext().deleteFile(fileName)
        End Sub
    

        Public Overloads Function getContext() As Context
        Return CType(Me.f_context, Context)
        End Function
    End Class

End Namespace

