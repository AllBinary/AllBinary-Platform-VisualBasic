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

    Public Class NullReader
        Inherits Reader
        Public Shared f_NULL_READER As NullReader

        Shared Sub New()
            NullReader.f_NULL_READER = New NullReader()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function read() As Integer
        Return -1
        End Function
    

        Public Overloads Overrides Function read(ByVal cbuf As Char(), ByVal off As Integer, ByVal len As Integer) As Integer
        Return -1
        End Function
    

        Public Overloads Overrides Function ready() As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Function skip(ByVal n As Long) As Long
        Return 0L
        End Function
    

        Public Overloads Overrides Sub close()
        End Sub
    End Class

End Namespace

