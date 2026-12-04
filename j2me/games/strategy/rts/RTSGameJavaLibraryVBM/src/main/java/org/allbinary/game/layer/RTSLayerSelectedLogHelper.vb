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

    Public Class RTSLayerSelectedLogHelper
        Inherits RTSLayerLogHelper
        Public f_logUtil As LogUtil
        Public f_commonSeps As CommonSeps
        Public f_positionStrings As PositionStrings
        Public f_TRACKTO_TURNTO As String
        Public Shared f_instanceC As RTSLayerSelectedLogHelper

        Shared Sub New()
            RTSLayerSelectedLogHelper.f_instanceC = New RTSLayerSelectedLogHelper()
        End Sub

        Public Sub New()
            Me.jfields_RTSLayerSelectedLogHelper()
        End Sub

        Private Sub jfields_RTSLayerSelectedLogHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_positionStrings = PositionStrings.getInstance()
            Me.f_TRACKTO_TURNTO = "trackTo:turnTo"
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSLayerSelectedLogHelper
        Return RTSLayerSelectedLogHelper.f_instanceC
        End Function
    

        Public Overloads Overrides Sub setClosestGeographicMapCellHistory(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal pathsList As BasicArrayList)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(CommonLabels.getInstance().f_START)
        stringBuffer.appendint(pathsList.size())
        stringBuffer.append(" -> ")
        stringBuffer.append(StringUtil.getInstance().toString(pathsList))
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: setClosestGeographicMapCellHistory")
        End Sub
    

        Public Overloads Overrides Sub trackTo(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal nextUnvisitedPathGeographicMapCellPosition As GeographicMapCellPosition, ByVal dx As Integer, ByVal dy As Integer, ByVal reason As String)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(StringUtil.getInstance().toString(nextUnvisitedPathGeographicMapCellPosition))
        stringBuffer.append(Me.f_positionStrings.f_DX_LABEL)
        stringBuffer.appendint(dx)
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_positionStrings.f_DY_LABEL)
        stringBuffer.appendint(dy)
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(reason)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "selected: trackTo")
        End Sub
    

        Public Overloads Overrides Sub turnTo(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal dx As Integer, ByVal dy As Integer, ByVal angleInfo_ As AngleInfo, ByVal angle_ As Integer, ByVal movementAngle As NamedAngle, ByVal evading As Boolean, ByVal targetAngle As Integer)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(associatedAdvancedRTSGameLayer.getName())
        stringBuffer.append(" steering - ")
        stringBuffer.append(Me.f_positionStrings.f_DX_LABEL)
        stringBuffer.appendint(dx)
        stringBuffer.append(Me.f_commonSeps.f_SPACE)
        stringBuffer.append(Me.f_positionStrings.f_DY_LABEL)
        stringBuffer.appendint(dy)
        stringBuffer.append(" angle: ")
        stringBuffer.appendint(angle_)
        stringBuffer.append(" movementAngle: ")
        stringBuffer.append(movementAngle.f_name)
        stringBuffer.append(Me.f_commonSeps.f_FORWARD_SLASH)
        stringBuffer.appendshort(movementAngle.getValue())
        If angleInfo_ IsNot Nothing Then
            Dim angleIncrement As Short = angleInfo_.getAngleIncrementInfo().getAngleIncrement()
            stringBuffer.append(" angleIncrement: ")
            stringBuffer.appendshort(angleIncrement)
        End If
        stringBuffer.append(" Evading: ")
        stringBuffer.appendboolean(evading)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub doneMoving(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - done moving 0,0")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub closeEnough(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - close enough")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub movingLeft(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingLeft")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub movingRight(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingRight")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub movingUp(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingUp")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub movingDown(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingDown")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub currentMoveEnded(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - correct angle, but movement not needed for current deltas so reseting movement angle")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub evade(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - evade")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub rotateLeft(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - rotating left")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub rotateRight(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - rotating right")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub handle(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal movementAngle As NamedAngle)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - movementAngle: ").append(movementAngle.f_name).append(Me.f_commonSeps.f_FORWARD_SLASH).appendshort(movementAngle.getValue())), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub noRotation(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(" steering - Do not rotate")), Me, Me.f_TRACKTO_TURNTO)
        End Sub
    

        Public Overloads Overrides Sub notOnPath(ByVal associatedAdvancedRTSGameLayer As PathFindingLayerInterface, ByVal geographicMapCellHistory_ As GeographicMapCellHistory, ByVal currentGeographicMapCellPosition As GeographicMapCellPosition, ByVal pathList As BasicArrayList)
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(associatedAdvancedRTSGameLayer.getName()).append(CommonSeps.getInstance().f_SPACE).appendint(geographicMapCellHistory_.getTotalVisited()).append(CommonSeps.getInstance().f_SPACE).append(stringUtil_.toString(currentGeographicMapCellPosition)).append(" - trying to move but not on path: ").append(stringUtil_.toString(pathList))), Me, "turnTo")
        End Sub
    End Class

End Namespace

