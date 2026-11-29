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

    Public Class MyGraphicItemEventSource
        Public f_command As String
        Public f_treeNode As MutableTreeNode
        Public f_angle As Double

        Private Sub jfields_MyGraphicItemEventSource()
            Me.f_angle = 0
        End Sub
    

        Public Sub New(ByVal command As String, ByVal treeNode As MutableTreeNode)
            Me.jfields_MyGraphicItemEventSource()
        Me.f_command = command
        Me.f_treeNode = treeNode
        End Sub
    

        Public Sub New(ByVal command As String, ByVal angle As Double, ByVal treeNode As MutableTreeNode)
            Me.jfields_MyGraphicItemEventSource()
        Me.f_command = command
        Me.f_treeNode = treeNode
        Me.setAngle(angle)
        End Sub
    

        Public Overridable Overloads Function getCommand() As String
        Return Me.f_command
        End Function
    

        Public Overridable Overloads Function getTreeNode() As MutableTreeNode
        Return Me.f_treeNode
        End Function
    

        Public Overridable Overloads Function getAngle() As Double
        Return Me.f_angle
        End Function
    

        Public Overridable Overloads Sub setAngle(ByVal angle As Double)
        Me.f_angle = angle
        End Sub
    End Class

End Namespace

