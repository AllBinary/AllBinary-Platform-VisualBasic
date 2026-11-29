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

    Public Class RandomRotationFactory
        Public f_myRandomFactory As MyRandomFactory
        Public f_angleFactory As AngleFactory
        Public Shared f_instance As RandomRotationFactory

        Shared Sub New()
            RandomRotationFactory.f_instance = New RandomRotationFactory()
        End Sub

        Public Sub New()
            Me.jfields_RandomRotationFactory()
        End Sub

        Private Sub jfields_RandomRotationFactory()
            Me.f_myRandomFactory = MyRandomFactory.getInstance()
            Me.f_angleFactory = AngleFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As RandomRotationFactory
        Return RandomRotationFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceList(ByVal vector As BasicArrayList, ByVal howMuch As Integer) As BasicArrayList
        Dim graphicsPipe As BasicGraphicsPipeline = New BasicGraphicsPipeline(vector)
        graphicsPipe.createMatrix()
        graphicsPipe.rotateToAngle(Me.f_angleFactory.getAt(Me.getNextRandomAngle(howMuch)))
        Return graphicsPipe.getMatrix()
        End Function
    

        Public Overridable Overloads Function getNextRandomAngle(ByVal howMuch As Integer) As Integer
        Return Me.f_myRandomFactory.getNextInt(howMuch * 10)
        End Function
    End Class

End Namespace

