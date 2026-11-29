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

    Public Class AbFileInputStream
        Inherits InputStream
        Public f_fileInputStream As FileInputStream
    

        Public Sub New(ByVal fileInputStream As FileInputStream)
        Me.f_fileInputStream = fileInputStream
        End Sub
    

        Public Overloads Overrides Sub mark(ByVal readlimit As Integer)
        Me.f_fileInputStream.mark(readlimit)
        End Sub
    

        Public Overloads Overrides Function markSupported() As Boolean
        Return Me.f_fileInputStream.markSupported()
        End Function
    

        Public Overloads Overrides Sub reset()
        Me.f_fileInputStream.reset()
        End Sub
    

        Public Overloads Overrides Function available() As Integer
        Return Me.f_fileInputStream.available()
        End Function
    

        Public Overloads Overrides Sub close()
        Me.f_fileInputStream.close()
        End Sub
    

        Public Overridable Overloads Function getChannel() As FileChannel
        Return Me.f_fileInputStream.getChannel()
        End Function
    

        Public Overloads Overrides Function read() As Integer
        Return Me.f_fileInputStream.read()
        End Function
    

        Public Overloads Overrides Function read(ByVal b As SByte()) As Integer
        Return Me.f_fileInputStream.read(b)
        End Function
    

        Public Overloads Overrides Function read(ByVal buffer As SByte(), ByVal offset As Integer, ByVal count As Integer) As Integer
        Return Me.f_fileInputStream.read(buffer, offset, count)
        End Function
    

        Public Overloads Overrides Function skip(ByVal n As Long) As Long
        Return Me.f_fileInputStream.skip(n)
        End Function
    End Class

End Namespace

