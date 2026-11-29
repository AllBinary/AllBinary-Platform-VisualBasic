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

    Public Class GameSpeed
        Public Shared f_instance As GameSpeed

        Shared Sub New()
            GameSpeed.f_instance = New GameSpeed()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overloads Function getSpeed() As Integer
        Dim speedGameConfiguration As GameConfiguration = GameConfigurationCentral.getInstance().f_SPEED
        Return ((speedGameConfiguration.getMaxValue().intValue() - speedGameConfiguration.getValue().intValue()) + 1)
        End Function
    

        Public Overloads Function getDelay() As Integer
        Dim speedGameConfiguration As GameConfiguration = GameConfigurationCentral.getInstance().f_SPEED
        Return 19 * (speedGameConfiguration.getMaxValue().intValue() - speedGameConfiguration.getValue().intValue())
        End Function
    

        Public Shared Overloads Function getInstance() As GameSpeed
        Return GameSpeed.f_instance
        End Function
    End Class

End Namespace

