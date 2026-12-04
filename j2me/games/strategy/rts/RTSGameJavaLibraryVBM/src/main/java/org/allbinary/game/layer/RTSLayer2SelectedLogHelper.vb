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

    Public Class RTSLayer2SelectedLogHelper
        Inherits RTSLayer2LogHelper
        Public f_logUtil As LogUtil
        Public f_TRACK_TO_FIRE_OR_MOVE As String
        Public f_BUILDING_CHASE As String
        Public Shared f_instanceC As RTSLayer2SelectedLogHelper

        Shared Sub New()
            RTSLayer2SelectedLogHelper.f_instanceC = New RTSLayer2SelectedLogHelper()
        End Sub

        Public Sub New()
            Me.jfields_RTSLayer2SelectedLogHelper()
        End Sub

        Private Sub jfields_RTSLayer2SelectedLogHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_TRACK_TO_FIRE_OR_MOVE = "trackTo:fireOrMove"
            Me.f_BUILDING_CHASE = "buildingChase"
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSLayer2SelectedLogHelper
        Return RTSLayer2SelectedLogHelper.f_instanceC
        End Function
    

        Public Overloads Overrides Sub steeringUp(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" steering - Up")), Me, Me.f_TRACK_TO_FIRE_OR_MOVE)
        End Sub
    

        Public Overloads Overrides Sub steeringFireOrStop(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" steering - Fire/All Stop")), Me, Me.f_TRACK_TO_FIRE_OR_MOVE)
        End Sub
    

        Public Overloads Overrides Sub buildingAbove(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" Building Above")), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overloads Overrides Sub buildingChaseLeft(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" steering - Going Left: ").appendint(angle)), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overloads Overrides Sub buildingChaseRight(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" steering - Going Right: ").appendint(angle)), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overloads Overrides Sub buildingDown(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" Building Below")), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overloads Overrides Sub buildingChaseDown(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" steering - Going Down: ").appendint(angle)), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overloads Overrides Sub buildingChaseUp(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" steering - Going Up: ").appendint(angle)), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overridable Overloads Sub buildingLeft(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" Building Left")), Me, Me.f_BUILDING_CHASE)
        End Sub
    

        Public Overridable Overloads Sub buildingRight(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(" Building Right")), Me, Me.f_BUILDING_CHASE)
        End Sub
    End Class

End Namespace

