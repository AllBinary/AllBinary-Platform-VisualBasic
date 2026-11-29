' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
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

    Public Class ShapeTypeFactory
        Public f_KEY_LINE As String
        Public f_KEY_CIRCLE As String
        Public f_KEY_RECTANGLE As String
        Public f_KEY_RECT As String
        Public f_LINE As ShapeType
        Public f_CIRCLE As ShapeType
        Public f_RECTANGLE As ShapeType
        Public Shared f_instance As ShapeTypeFactory

        Shared Sub New()
            ShapeTypeFactory.f_instance = New ShapeTypeFactory()
        End Sub

        Private Sub jfields_ShapeTypeFactory()
            Me.f_KEY_LINE = "line"
            Me.f_KEY_CIRCLE = "circle"
            Me.f_KEY_RECTANGLE = "rectangle"
            Me.f_KEY_RECT = "rect"
        End Sub
    

        Public Shared Overloads Function getInstance() As ShapeTypeFactory
        Return ShapeTypeFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ShapeTypeFactory()
        Me.f_LINE = New ShapeType(Me.f_KEY_LINE)
        Me.f_CIRCLE = New ShapeType(Me.f_KEY_CIRCLE)
        Me.f_RECTANGLE = New ShapeType(Me.f_KEY_RECTANGLE)
        End Sub
    End Class

End Namespace

