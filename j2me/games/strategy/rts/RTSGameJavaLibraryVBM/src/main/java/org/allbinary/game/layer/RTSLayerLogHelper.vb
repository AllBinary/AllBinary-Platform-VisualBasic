' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class RTSLayerLogHelper
        Public Shared f_instance As RTSLayerLogHelper

        Shared Sub New()
            RTSLayerLogHelper.f_instance = New RTSLayerLogHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSLayerLogHelper
        Return RTSLayerLogHelper.f_instance
        End Function
    

        Public Overridable Overloads Sub setClosestGeographicMapCellHistory(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal pathsList As BasicArrayList)
        End Sub
    

        Public Overridable Overloads Sub trackTo(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition, ByVal dx As Integer, ByVal dy As Integer, ByVal reason As String)
        End Sub
    

        Public Overridable Overloads Sub turnTo(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal dx As Integer, ByVal dy As Integer, ByVal angleInfo_ As AngleInfo, ByVal angle_ As Integer, ByVal movementAngle As NamedAngle, ByVal evading As Boolean, ByVal targetAngle As Integer)
        End Sub
    

        Public Overridable Overloads Sub doneMoving(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub closeEnough(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub movingLeft(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub movingRight(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub movingUp(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub movingDown(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub currentMoveEnded(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub evade(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub rotateLeft(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub rotateRight(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub handle(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal movementAngle As NamedAngle)
        End Sub
    

        Public Overridable Overloads Sub noRotation(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub notOnPath(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal currentGeographicMapCellPosition As GeographicMapCellPosition, ByVal pathList As BasicArrayList)
        End Sub
    End Class

End Namespace

