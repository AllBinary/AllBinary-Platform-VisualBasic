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

    Public Class NoSound
        Inherits Sound
        Public Shared f_instance As NoSound

        Shared Sub New()
            NoSound.f_instance = New NoSound()
        End Sub
    

        Public Shared Overloads Function getInstance() As NoSound
        Return NoSound.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING)
        
        Me.setPlayerP(NoPlayer.f_NO_PLAYER)
        End Sub
    End Class

End Namespace

