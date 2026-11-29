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

    Public Class TagStrings
        Public f_DO_START_TAG As String
        Public Shared f_instance As TagStrings

        Shared Sub New()
            TagStrings.f_instance = New TagStrings()
        End Sub

        Public Sub New()
            Me.jfields_TagStrings()
        End Sub

        Private Sub jfields_TagStrings()
            Me.f_DO_START_TAG = "doStartTag"
        End Sub
    

        Public Shared Overloads Function getInstance() As TagStrings
        Return TagStrings.f_instance
        End Function
    End Class

End Namespace

