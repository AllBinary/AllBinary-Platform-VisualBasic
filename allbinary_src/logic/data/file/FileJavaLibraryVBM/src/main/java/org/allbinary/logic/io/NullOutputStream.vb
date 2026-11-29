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

    Public Class NullOutputStream
        Inherits OutputStream
        Public Shared f_NULL_OUTPUT_STREAM As NullOutputStream

        Shared Sub New()
            NullOutputStream.f_NULL_OUTPUT_STREAM = New NullOutputStream()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub write(ByVal b As Integer)
        End Sub
    

        Public Overloads Overrides Sub write(ByVal b As SByte(), ByVal off As Integer, ByVal len As Integer)
        End Sub
    

        Public Overloads Overrides Sub close()
        End Sub
    End Class

End Namespace

