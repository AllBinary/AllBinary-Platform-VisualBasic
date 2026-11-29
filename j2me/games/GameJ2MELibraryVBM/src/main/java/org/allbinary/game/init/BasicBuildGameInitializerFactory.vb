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

    Public Class BasicBuildGameInitializerFactory
        Implements GameInitializationInterfaceFactoryInterface
        Public Shared f_NULL_BASE_BUILD_GMAE_INITIALIZER_FACTORY As BasicBuildGameInitializerFactory

        Shared Sub New()
            BasicBuildGameInitializerFactory.f_NULL_BASE_BUILD_GMAE_INITIALIZER_FACTORY = New BasicBuildGameInitializerFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance() As GameInitializationInterface
        Return BaseGameInitialization.f_NULL_BASE_GAME_INITIALIZATION
        End Function

        Private Function jimpl_GameInitializationInterfaceFactoryInterface_getInstance_1() As GameInitializationInterface Implements GameInitializationInterfaceFactoryInterface.getInstance
            Return Me.getInstance()
        End Function
    End Class

End Namespace

