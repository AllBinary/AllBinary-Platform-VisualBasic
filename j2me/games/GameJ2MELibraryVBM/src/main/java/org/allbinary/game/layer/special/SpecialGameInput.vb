' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class SpecialGameInput
        Implements SpecialGameInputInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub up()
        End Sub
    

        Public Overridable Overloads Sub down()
        End Sub
    

        Public Overridable Overloads Sub right()
        End Sub
    

        Public Overridable Overloads Sub left()
        End Sub
    

        Public Overridable Overloads Sub strafeLeft()
        End Sub
    

        Public Overridable Overloads Sub strafeRight()
        End Sub
    

        Public Overridable Overloads Sub fire(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special1(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special2(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special3(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special4(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub special5(ByVal layerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub paintThreed(ByVal graphics_ As Graphics)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_up_1() Implements SpecialGameInputInterface.up
            Me.up()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_down_2() Implements SpecialGameInputInterface.down
            Me.down()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_right_3() Implements SpecialGameInputInterface.right
            Me.right()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_left_4() Implements SpecialGameInputInterface.left
            Me.left()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_strafeLeft_5() Implements SpecialGameInputInterface.strafeLeft
            Me.strafeLeft()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_strafeRight_6() Implements SpecialGameInputInterface.strafeRight
            Me.strafeRight()
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_fire_7(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.fire
            Me.fire(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special1_8(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special1
            Me.special1(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special2_9(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special2
            Me.special2(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special3_10(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special3
            Me.special3(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special4_11(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special4
            Me.special4(jp0, jp1)
        End Sub

        Private Sub jimpl_SpecialGameInputInterface_special5_12(ByVal jp0 As AllBinaryLayerManager, ByVal jp1 As GameKeyEvent) Implements SpecialGameInputInterface.special5
            Me.special5(jp0, jp1)
        End Sub

        Private Sub jimpl_PaintableInterface_paint_1(ByVal jp0 As Graphics) Implements PaintableInterface.paint
            Me.paint(jp0)
        End Sub

        Private Sub jimpl_PaintableInterface_paintThreed_2(ByVal jp0 As Graphics) Implements PaintableInterface.paintThreed
            Me.paintThreed(jp0)
        End Sub
    End Class

End Namespace

