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

    Public Class BasicTerrainInfo
        Public f_angle As Angle
        Public Shared f_NULL_BASIC_TERRAIN_INFO As BasicTerrainInfo

        Shared Sub New()
            BasicTerrainInfo.f_NULL_BASIC_TERRAIN_INFO = New BasicTerrainInfo(AngleFactory.getInstance().f_NOT_ANGLE)
        End Sub
    

        Public Sub New(ByVal angle_ As Angle)
        Me.f_angle = angle_
        End Sub
    

        Public Overridable Overloads Function getAngle() As Angle
        Return Me.f_angle
        End Function
    

        Public Overridable Overloads Sub setAngle(ByVal angle_ As Angle)
        Me.f_angle = angle_
        End Sub
    End Class

End Namespace

