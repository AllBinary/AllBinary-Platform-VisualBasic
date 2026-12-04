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

    Public Class MathData
        Public f_EQUALS As String
        Public f_PLUS As String
        Public f_GREATER_THAN As String
        Public f_MINUS As String
        Public f_DIVIDE As String
        Public f_MULTIPLY As String
        Public Shared f_instance As MathData

        Shared Sub New()
            MathData.f_instance = New MathData()
        End Sub

        Private Sub jfields_MathData()
            Me.f_PLUS = "+"
            Me.f_GREATER_THAN = ">"
        End Sub
    

        Public Shared Overloads Function getInstance() As MathData
        Return MathData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_MathData()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Me.f_EQUALS = commonSeps_.f_EQUALS
        Me.f_MINUS = commonSeps_.f_DASH
        Me.f_DIVIDE = commonSeps_.f_FORWARD_SLASH
        Me.f_MULTIPLY = CommonPhoneStrings.getInstance().f_STAR
        End Sub
    End Class

End Namespace

