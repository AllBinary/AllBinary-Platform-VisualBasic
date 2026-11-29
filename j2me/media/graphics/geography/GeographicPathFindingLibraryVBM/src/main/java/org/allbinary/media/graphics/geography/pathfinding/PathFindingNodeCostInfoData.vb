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

    Public Class PathFindingNodeCostInfoData
        Public f_MAX_TOTAL_COST As Integer
        Public f_MAX_NODE_COST As Integer
        Public Shared f_instance As PathFindingNodeCostInfoData

        Shared Sub New()
            PathFindingNodeCostInfoData.f_instance = New PathFindingNodeCostInfoData()
        End Sub

        Private Sub jfields_PathFindingNodeCostInfoData()
            Me.f_MAX_TOTAL_COST = JInteger.f_MAX_VALUE
            Me.f_MAX_NODE_COST = JInteger.f_MAX_VALUE \ 10000
        End Sub
    

        Public Shared Overloads Function getInstance() As PathFindingNodeCostInfoData
        Return PathFindingNodeCostInfoData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PathFindingNodeCostInfoData()
        End Sub
    End Class

End Namespace

