' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidAPI12KeyFactory
        Inherits AndroidAPI9KeyFactory
        Public Shared f_instance12 As Object

        Shared Sub New()
            AndroidAPI12KeyFactory.f_instance12 = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getAPI12Instance() As AndroidAPI12KeyFactory
        If JR.same(AndroidAPI12KeyFactory.f_instance12, NullUtil.getInstance().f_NULL_OBJECT) Then
            AndroidAPI12KeyFactory.f_instance12 = New AndroidAPI12KeyFactory()
        End If
        Return CType(AndroidAPI12KeyFactory.f_instance12, AndroidAPI12KeyFactory)
        End Function
    

        Public Sub New()
        Me.f_KEYCODE_BUTTON_1 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_1, "BUTTON 1")
        Me.f_KEYCODE_BUTTON_10 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_10, "BUTTON 10")
        Me.f_KEYCODE_BUTTON_11 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_11, "BUTTON 11")
        Me.f_KEYCODE_BUTTON_12 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_12, "BUTTON 12")
        Me.f_KEYCODE_BUTTON_13 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_13, "BUTTON 13")
        Me.f_KEYCODE_BUTTON_14 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_14, "BUTTON 14")
        Me.f_KEYCODE_BUTTON_15 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_15, "BUTTON 15")
        Me.f_KEYCODE_BUTTON_16 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_16, "BUTTON 16")
        Me.f_KEYCODE_BUTTON_2 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_2, "BUTTON 2")
        Me.f_KEYCODE_BUTTON_3 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_3, "BUTTON 3")
        Me.f_KEYCODE_BUTTON_4 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_4, "BUTTON 4")
        Me.f_KEYCODE_BUTTON_5 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_5, "BUTTON 5")
        Me.f_KEYCODE_BUTTON_6 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_6, "BUTTON 6")
        Me.f_KEYCODE_BUTTON_7 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_7, "BUTTON 7")
        Me.f_KEYCODE_BUTTON_8 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_8, "BUTTON 8")
        Me.f_KEYCODE_BUTTON_9 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_9, "BUTTON 9")
        End Sub
    End Class

End Namespace

