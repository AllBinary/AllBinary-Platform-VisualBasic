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

    Public Class PostGameCommandFactory
        Public Shared f_instance As PostGameCommandFactory

        Shared Sub New()
            PostGameCommandFactory.f_instance = New PostGameCommandFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PostGameCommandFactory
        Return PostGameCommandFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub addCommands(ByVal canvas_ As MyCanvas)
        Dim operatingSystemInterface_ As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        If Not (operatingSystemInterface_.isOverScan()) Then
            canvas_.addCommand(gameCommandsFactory_.f_TOGGLE_KEYBOARD)
        End If
        MultiPlayerGameFeatureFactory.getInstance().addCommands(canvas_)
        End Sub
    End Class

End Namespace

