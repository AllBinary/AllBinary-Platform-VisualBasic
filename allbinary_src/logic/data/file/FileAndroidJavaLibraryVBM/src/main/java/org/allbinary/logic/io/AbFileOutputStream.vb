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

    Public Class AbFileOutputStream
        Inherits OutputStream
        Public f_fileOutputStream As FileOutputStream
    

        Public Shared Overloads Function createFromAbFile(ByVal file_ As AbFile) As AbFileOutputStream
        Return New AbFileOutputStream(New FileOutputStream(AbFileNativeUtil.[get](file_)))
        End Function
    

        Public Shared Overloads Function createFromAbFileAppend(ByVal file_ As AbFile, ByVal append As Boolean) As AbFileOutputStream
        Return New AbFileOutputStream(New FileOutputStream(file_.getPath()))
        End Function
    

        Public Shared Overloads Function createFromFilePath(ByVal name As String) As AbFileOutputStream
        Return New AbFileOutputStream(New FileOutputStream(name))
        End Function
    

        Public Shared Overloads Function createFromFilePathAppend(ByVal name As String, ByVal append As Boolean) As AbFileOutputStream
        Return New AbFileOutputStream(New FileOutputStream(name))
        End Function
    

        Public Sub New(ByVal fileOutputStream As FileOutputStream)
        Me.f_fileOutputStream = fileOutputStream
        End Sub
    

        Public Overloads Overrides Sub close()
        Me.f_fileOutputStream.close()
        End Sub
    

        Public Overridable Overloads Function getChannel() As FileChannel
        Return Me.f_fileOutputStream.getChannel()
        End Function
    

        Public Overloads Overrides Sub write(ByVal buffer As SByte())
        Me.f_fileOutputStream.write(buffer)
        End Sub
    

        Public Overloads Overrides Sub write(ByVal buffer As SByte(), ByVal offset As Integer, ByVal count As Integer)
        Me.f_fileOutputStream.write(buffer, offset, count)
        End Sub
    

        Public Overloads Overrides Sub write(ByVal b As Integer)
        Me.f_fileOutputStream.write(b)
        End Sub
    End Class

End Namespace

