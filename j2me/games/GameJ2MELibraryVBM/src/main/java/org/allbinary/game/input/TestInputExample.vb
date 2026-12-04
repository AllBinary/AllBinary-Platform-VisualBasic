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

    Public Class TestInputExample
        Implements TestInputInterface
        Public f_testValue As Integer

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub up()
        End Sub
    

        Public Overridable Overloads Sub down()
        End Sub
    

        Public Overridable Overloads Sub left()
        Me.f_testValue += 1
        End Sub
    

        Public Overridable Overloads Sub right()
        Me.f_testValue -= 1
        End Sub
    

        Public Overridable Overloads Sub strafeLeft()
        End Sub
    

        Public Overridable Overloads Sub strafeRight()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub

        Private Sub jimpl_TestInputInterface_up_1() Implements TestInputInterface.up
            Me.up()
        End Sub

        Private Sub jimpl_TestInputInterface_down_2() Implements TestInputInterface.down
            Me.down()
        End Sub

        Private Sub jimpl_TestInputInterface_left_3() Implements TestInputInterface.left
            Me.left()
        End Sub

        Private Sub jimpl_TestInputInterface_right_4() Implements TestInputInterface.right
            Me.right()
        End Sub

        Private Sub jimpl_TestInputInterface_strafeLeft_5() Implements TestInputInterface.strafeLeft
            Me.strafeLeft()
        End Sub

        Private Sub jimpl_TestInputInterface_strafeRight_6() Implements TestInputInterface.strafeRight
            Me.strafeRight()
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub
    End Class

End Namespace

