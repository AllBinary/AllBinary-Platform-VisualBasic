' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullWriter
        Inherits Writer
        Public Shared f_NULL_WRITER As NullWriter

        Shared Sub New()
            NullWriter.f_NULL_WRITER = New NullWriter()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub write(ByVal c As Integer)
        End Sub
    

        Public Overloads Overrides Sub write(ByVal cbuf As Char(), ByVal off As Integer, ByVal len As Integer)
        End Sub
    

        Public Overloads Overrides Sub write(ByVal str As String)
        End Sub
    

        Public Overloads Overrides Sub write(ByVal str As String, ByVal off As Integer, ByVal len As Integer)
        End Sub
    

        Public Overloads Overrides Sub flush()
        End Sub
    

        Public Overloads Overrides Sub close()
        End Sub
    End Class

End Namespace

