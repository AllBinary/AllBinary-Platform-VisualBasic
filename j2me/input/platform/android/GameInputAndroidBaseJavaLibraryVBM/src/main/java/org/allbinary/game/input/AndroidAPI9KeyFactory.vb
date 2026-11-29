' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidAPI9KeyFactory
        Inherits AndroidKeyFactory
        Public Shared f_instance As Object

        Shared Sub New()
            AndroidAPI9KeyFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidAPI9KeyFactory
        If JR.same(AndroidAPI9KeyFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            AndroidAPI9KeyFactory.f_instance = New AndroidAPI9KeyFactory()
        End If
        Return CType(AndroidAPI9KeyFactory.f_instance, AndroidAPI9KeyFactory)
        End Function
    

        Public Sub New()
        Me.f_KEYCODE_BUTTON_L1 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_L1, "BUTTON L1")
        Me.f_KEYCODE_BUTTON_R1 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_R1, "BUTTON R1")
        Me.f_KEYCODE_BUTTON_THUMBR = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_THUMBR, "BUTTON THUMBR")
        Me.f_KEYCODE_BUTTON_THUMBL = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_THUMBL, "BUTTON THUMBL")
        Me.f_KEYCODE_BUTTON_START = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_START, "BUTTON START")
        Me.f_KEYCODE_BUTTON_MODE = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_MODE, "BUTTON MODE")
        Me.f_KEYCODE_BUTTON_B = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_B, "BUTTON B")
        Me.f_KEYCODE_BUTTON_A = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_A, "BUTTON A")
        Me.f_KEYCODE_BUTTON_X = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_X, "BUTTON X")
        Me.f_KEYCODE_BUTTON_Y = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_Y, "BUTTON Y")
        Me.f_KEYCODE_BUTTON_L2 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_L2, "BUTTON L2")
        Me.f_KEYCODE_BUTTON_R2 = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_R2, "BUTTON R2")
        Me.f_KEYCODE_BUTTON_SELECT = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_SELECT, "BUTTON SELECT")
        Me.f_KEYCODE_BUTTON_C = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_C, "BUTTON C")
        Me.f_KEYCODE_BUTTON_Z = New AndroidGameKey(KeyEvent.f_KEYCODE_BUTTON_Z, "BUTTON Z")
        End Sub
    End Class

End Namespace

