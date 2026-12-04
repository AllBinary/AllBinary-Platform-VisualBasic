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

    Public Class CancelTouchButtonInputFactory
        Public f_cancelInputArray As TouchButtonInput()
        Public Shared f_instance As Object

        Shared Sub New()
            CancelTouchButtonInputFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_CancelTouchButtonInputFactory()
            Me.f_cancelInputArray = New TouchButtonInput((InputFactory.getInstance().f_MAX) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As CancelTouchButtonInputFactory
        If JR.same(CancelTouchButtonInputFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            CancelTouchButtonInputFactory.f_instance = New CancelTouchButtonInputFactory()
        End If
        Return CType(CancelTouchButtonInputFactory.f_instance, CancelTouchButtonInputFactory)
        End Function
    

        Public Sub New()
            Me.jfields_CancelTouchButtonInputFactory()
        Dim basicTouchInputFactory_ As BasicTouchInputFactory = BasicTouchInputFactory.getInstance()
        If True Then
        Dim index As Integer = Me.f_cancelInputArray.Length - 1
        Do While index >= 0
            Me.f_cancelInputArray(index) = basicTouchInputFactory_.f_NONE
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Me.f_cancelInputArray(basicTouchInputFactory_.f_UP.getSourceId()) = basicTouchInputFactory_.f_DOWN
        Me.f_cancelInputArray(basicTouchInputFactory_.f_DOWN.getSourceId()) = basicTouchInputFactory_.f_UP
        Me.f_cancelInputArray(basicTouchInputFactory_.f_LEFT.getSourceId()) = basicTouchInputFactory_.f_RIGHT
        Me.f_cancelInputArray(basicTouchInputFactory_.f_RIGHT.getSourceId()) = basicTouchInputFactory_.f_LEFT
        End Sub
    

        Public Overridable Overloads Function getCancel(ByVal touchButtonInput_ As TouchButtonInput) As TouchButtonInput
        Return Me.f_cancelInputArray(touchButtonInput_.getSourceId())
        End Function
    End Class

End Namespace

