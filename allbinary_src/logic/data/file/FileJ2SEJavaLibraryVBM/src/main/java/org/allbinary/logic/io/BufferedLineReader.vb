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

    Public Class BufferedLineReader
        Public f_tmpIn As BufferedReader
    

        Public Sub New(ByVal file_ As AbFile)
        Me.f_tmpIn = New BufferedReader(New FileReader(AbFileNativeUtil.[get](file_)))
        End Sub
    

        Public Overridable Overloads Sub readUpToLines(ByVal readAheadIndex As Long)
        End Sub
    

        Public Overridable Overloads Function readLine() As String
        Return Me.f_tmpIn.readLine()
        End Function
    

        Public Overridable Overloads Function ready() As Boolean
        Return Me.f_tmpIn.ready()
        End Function
    

        Public Overridable Overloads Function getSize() As Long
        Return 0
        End Function
    

        Public Overridable Overloads Function getCurrent() As Integer
        Return 0
        End Function
    End Class

End Namespace

