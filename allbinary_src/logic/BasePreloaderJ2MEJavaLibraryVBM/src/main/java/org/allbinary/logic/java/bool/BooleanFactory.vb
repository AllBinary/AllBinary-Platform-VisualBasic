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

    Public Class BooleanFactory
        Public f_TRUE As Object
        Public f_FALSE As Object
        Public f_TRUE_STRING As String
        Public f_FALSE_STRING As String
        Public f_YES As String
        Public f_NO As String
        Public Shared f_instance As BooleanFactory

        Shared Sub New()
            BooleanFactory.f_instance = New BooleanFactory()
        End Sub

        Public Sub New()
            Me.jfields_BooleanFactory()
        End Sub

        Private Sub jfields_BooleanFactory()
            Me.f_TRUE = JR.boxBoolean(True)
            Me.f_FALSE = JR.boxBoolean(False)
            Me.f_TRUE_STRING = JR.toString(Me.f_TRUE)
            Me.f_FALSE_STRING = JR.toString(Me.f_FALSE)
            Me.f_YES = "yes"
            Me.f_NO = "no"
        End Sub
    

        Public Shared Overloads Function getInstance() As BooleanFactory
        Return BooleanFactory.f_instance
        End Function
    

        Public Overridable Overloads Function toStringb(ByVal bool As Boolean) As String
        If bool Then
            Return Me.f_TRUE_STRING
        Else
            Return Me.f_FALSE_STRING
        End If
        End Function
    End Class

End Namespace

