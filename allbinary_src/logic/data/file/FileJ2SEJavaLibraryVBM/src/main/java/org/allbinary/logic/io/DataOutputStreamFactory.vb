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

    Public Class DataOutputStreamFactory
        Public Shared f_instance As DataOutputStreamFactory

        Shared Sub New()
            DataOutputStreamFactory.f_instance = New DataOutputStreamFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DataOutputStreamFactory
        Return DataOutputStreamFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceForAbFile(ByVal file_ As AbFile) As AbDataOutputStream
        Dim idFileOutputStream As AbFileOutputStream = AbFileOutputStream.createFromAbFile(file_)
        Dim idOutData As AbDataOutputStream = New AbDataOutputStream(idFileOutputStream)
        Return idOutData
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal filePath As String, ByVal fileName As String) As AbDataOutputStream
        Dim fileStreamFactory_ As FileStreamFactory = FileStreamFactory.getInstance()
        Dim fileOutputStream As AbFileOutputStream = fileStreamFactory_.getFileOutputStreamInstance(filePath, fileName)
        Dim idOutData As AbDataOutputStream = New AbDataOutputStream(fileOutputStream)
        Return idOutData
        End Function
    End Class

End Namespace

