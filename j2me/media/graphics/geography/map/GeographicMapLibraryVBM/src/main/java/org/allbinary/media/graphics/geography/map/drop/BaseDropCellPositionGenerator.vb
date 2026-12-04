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

    Public Class BaseDropCellPositionGenerator
        Implements DropCellPositionGeneratorInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overridable Overloads Sub update(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager, ByVal geographicMapInterface_ As BasicGeographicMap)
        End Sub
    

        Public Overridable Overloads Function isDropAllowedAt(ByVal geographicMapCellPosition_ As GeographicMapCellPosition) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        End Sub

        Private Function jimpl_DropCellPositionGeneratorInterface_getName_1() As String Implements DropCellPositionGeneratorInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_DropCellPositionGeneratorInterface_update_2(ByVal jp0 As AllBinaryGameLayerManager, ByVal jp1 As BasicGeographicMap) Implements DropCellPositionGeneratorInterface.update
            Me.update(jp0, jp1)
        End Sub

        Private Sub jimpl_DropCellPositionGeneratorInterface_processTick_3(ByVal jp0 As AllBinaryLayerManager) Implements DropCellPositionGeneratorInterface.processTick
            Me.processTick(jp0)
        End Sub

        Private Function jimpl_DropCellPositionGeneratorInterface_isDropAllowedAt_4(ByVal jp0 As GeographicMapCellPosition) As Boolean Implements DropCellPositionGeneratorInterface.isDropAllowedAt
            Return Me.isDropAllowedAt(jp0)
        End Function
    End Class

End Namespace

