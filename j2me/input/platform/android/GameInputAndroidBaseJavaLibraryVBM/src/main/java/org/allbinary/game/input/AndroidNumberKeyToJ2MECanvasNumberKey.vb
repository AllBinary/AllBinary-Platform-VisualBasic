' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AndroidNumberKeyToJ2MECanvasNumberKey
        Public Shared f_androidtoJavaMicroEditionKeyMap As Integer()

        Shared Sub New()
            AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap = New Integer((17) - 1) {}
        End Sub
    

        Public Shared Overloads Sub init()
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_0) = Canvas.f_KEY_NUM0
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_1) = Canvas.f_KEY_NUM1
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_2) = Canvas.f_KEY_NUM2
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_3) = Canvas.f_KEY_NUM3
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_4) = Canvas.f_KEY_NUM4
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_5) = Canvas.f_KEY_NUM5
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_6) = Canvas.f_KEY_NUM6
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_7) = Canvas.f_KEY_NUM7
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_8) = Canvas.f_KEY_NUM8
        AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(KeyEvent.f_KEYCODE_9) = Canvas.f_KEY_NUM9
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getKey(ByVal key As Integer) As Integer
        If key < AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap.Length Then
            Dim value As Integer = AndroidNumberKeyToJ2MECanvasNumberKey.f_androidtoJavaMicroEditionKeyMap(key)
            If value <> 0 Then
                Return value
            End If
        End If
        Return key
        End Function
    End Class

End Namespace

