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

    Public Class HtmlNameMathData
        Public f_EQUALS As String
        Public f_PLUS As String
        Public f_MINUS As String
        Public f_DIVIDE As String
        Public f_MULTIPLY As String
        Public Shared f_instance As HtmlNameMathData

        Shared Sub New()
            HtmlNameMathData.f_instance = New HtmlNameMathData()
        End Sub

        Private Sub jfields_HtmlNameMathData()
            Me.f_EQUALS = "_EQUALS_"
            Me.f_PLUS = "_PLUS_"
            Me.f_MINUS = "_MINUS_"
            Me.f_DIVIDE = "_DIVIDE_"
            Me.f_MULTIPLY = "_MULTIPLY_"
        End Sub
    

        Public Shared Overloads Function getInstance() As HtmlNameMathData
        Return HtmlNameMathData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HtmlNameMathData()
        End Sub
    End Class

End Namespace

