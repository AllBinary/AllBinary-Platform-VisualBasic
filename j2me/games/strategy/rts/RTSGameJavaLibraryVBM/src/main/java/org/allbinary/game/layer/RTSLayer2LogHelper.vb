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

    Public Class RTSLayer2LogHelper
        Public Shared f_instance As RTSLayer2LogHelper

        Shared Sub New()
            RTSLayer2LogHelper.f_instance = New RTSLayer2LogHelper()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSLayer2LogHelper
        Return RTSLayer2LogHelper.f_instance
        End Function
    

        Public Overridable Overloads Sub steeringUp(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub steeringFireOrStop(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub buildingAbove(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub buildingChaseLeft(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        End Sub
    

        Public Overridable Overloads Sub buildingChaseRight(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        End Sub
    

        Public Overridable Overloads Sub buildingDown(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        End Sub
    

        Public Overridable Overloads Sub buildingChaseDown(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        End Sub
    

        Public Overridable Overloads Sub buildingChaseUp(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface, ByVal angle As Integer)
        End Sub
    

        Public Overridable Overloads Sub buildingLeft()
        End Sub
    

        Public Overridable Overloads Sub buildingRight()
        End Sub
    End Class

End Namespace

