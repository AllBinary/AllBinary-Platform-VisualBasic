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

    Public Class GenericConfigData
        Public Shared f_RELATIVE_PATH As String
        Public Shared f_CONFIG_PATH As String
        Public Shared f_MODULE_RELATIVE_PATH As String
        Public Shared f_GAME_MODULE_RELATIVE_PATH As String
        Public Shared f_MMO_GAME_MODULE_RELATIVE_PATH As String
        Public Shared f_FREE_MMO_GAME_MODULE_RELATIVE_PATH As String

        Shared Sub New()
            GenericConfigData.f_RELATIVE_PATH = "./"
            GenericConfigData.f_CONFIG_PATH = "modules/configs/"
            GenericConfigData.f_MODULE_RELATIVE_PATH = JR.str(GenericConfigData.f_RELATIVE_PATH) & JR.str(GenericConfigData.f_CONFIG_PATH) & "allbinary/input/automation/module/"
            GenericConfigData.f_GAME_MODULE_RELATIVE_PATH = JR.str(GenericConfigData.f_MODULE_RELATIVE_PATH) & "game/"
            GenericConfigData.f_MMO_GAME_MODULE_RELATIVE_PATH = JR.str(GenericConfigData.f_GAME_MODULE_RELATIVE_PATH) & "mmog/"
            GenericConfigData.f_FREE_MMO_GAME_MODULE_RELATIVE_PATH = "free/"
        End Sub
    

        Public Sub New()
        End Sub
    End Class

End Namespace

