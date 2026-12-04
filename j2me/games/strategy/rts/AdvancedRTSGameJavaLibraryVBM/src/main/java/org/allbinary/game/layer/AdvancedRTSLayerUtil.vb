' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class AdvancedRTSLayerUtil
        Public Shared f_instance As AdvancedRTSLayerUtil

        Shared Sub New()
            AdvancedRTSLayerUtil.f_instance = New AdvancedRTSLayerUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AdvancedRTSLayerUtil
        Return AdvancedRTSLayerUtil.f_instance
        End Function
    

        Public Overloads Function createFakeRTSLayerHashtable(ByVal baseRaceTrackGeographicMap_ As BaseRaceTrackGeographicMap) As ABHashtable
        Dim hashtable_ As ABHashtable = RTSLayerUtil.getInstance().createFakeRTSLayerHashtable(baseRaceTrackGeographicMap_)
        hashtable_.put(WorkWaypoint.f_ID, SmallIntegerSingletonFactory.getInstance().getAt(50))
        Return hashtable_
        End Function
    End Class

End Namespace

