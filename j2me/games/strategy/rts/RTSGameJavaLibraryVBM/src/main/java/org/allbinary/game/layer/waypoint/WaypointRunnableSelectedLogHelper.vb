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

    Public Class WaypointRunnableSelectedLogHelper
        Inherits WaypointRunnableLogHelper
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instanceC As WaypointRunnableSelectedLogHelper

        Shared Sub New()
            WaypointRunnableSelectedLogHelper.f_instanceC = New WaypointRunnableSelectedLogHelper()
        End Sub

        Public Sub New()
            Me.jfields_WaypointRunnableSelectedLogHelper()
        End Sub

        Private Sub jfields_WaypointRunnableSelectedLogHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As WaypointRunnableSelectedLogHelper
        Return WaypointRunnableSelectedLogHelper.f_instanceC
        End Function
    

        Public Overloads Overrides Sub start(ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(Me.f_commonStrings.f_START_RUNNABLE)), Me, Me.f_commonStrings.f_RUN)
        End Sub
    

        Public Overloads Overrides Sub [end](ByVal pathFindingLayerInterface_ As PathFindingLayerInterface)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(pathFindingLayerInterface_.getName()).append(Me.f_commonStrings.f_END_RUNNABLE)), Me, Me.f_commonStrings.f_RUN)
        End Sub
    End Class

End Namespace

