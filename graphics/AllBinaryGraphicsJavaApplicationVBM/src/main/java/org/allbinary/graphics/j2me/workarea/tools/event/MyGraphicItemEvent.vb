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

    Public Class MyGraphicItemEvent
        Inherits EventObject
    

        Public Sub New(ByVal source As Object)
            MyBase.New(source)
        
        End Sub
    

        Public Overridable Overloads Function getSource() As Object
        Return MyBase.getSource()
        End Function
    

        Public Overrides Function ToString() As String
        Return MyBase.ToString()
        End Function
    

        Public Overridable Overloads Function getCommand() As String
        Dim myEventSource As MyGraphicItemEventSource = CType(Me.getSource(), MyGraphicItemEventSource)
        Return myEventSource.getCommand()
        End Function
    

        Public Overridable Overloads Function getTreeNode() As MutableTreeNode
        Dim myEventSource As MyGraphicItemEventSource = CType(Me.getSource(), MyGraphicItemEventSource)
        Return myEventSource.getTreeNode()
        End Function
    

        Public Overridable Overloads Function getAngle() As Double
        Dim myEventSource As MyGraphicItemEventSource = CType(Me.getSource(), MyGraphicItemEventSource)
        Return myEventSource.getAngle()
        End Function
    End Class

End Namespace

