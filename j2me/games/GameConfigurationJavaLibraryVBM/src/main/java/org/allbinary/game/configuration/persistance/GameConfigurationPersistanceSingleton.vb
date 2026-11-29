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

    Public Class GameConfigurationPersistanceSingleton
        Inherits KeyValuePersistance
        Public Shared f_GAME_PERSISTANCE As GameConfigurationPersistanceSingleton

        Shared Sub New()
            GameConfigurationPersistanceSingleton.f_GAME_PERSISTANCE = New GameConfigurationPersistanceSingleton()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameConfigurationPersistanceSingleton
        Return GameConfigurationPersistanceSingleton.f_GAME_PERSISTANCE
        End Function
    

        Public Sub New()
            MyBase.New(GamePersistanceStrings.getInstance().f_SAVED_GAME_CONFIGURATION_RECORD_ID)
        
        End Sub
    End Class

End Namespace

