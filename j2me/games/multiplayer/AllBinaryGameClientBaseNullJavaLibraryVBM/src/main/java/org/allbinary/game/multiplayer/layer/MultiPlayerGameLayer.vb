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

    Public Class MultiPlayerGameLayer
        Inherits CollidableDestroyableDamageableLayer
        Implements MultiPlayerGameLayerInterface
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal groupInterface_ As Group(), ByVal name As String, ByVal layerInfo As Rectangle, ByVal viewPosition As ViewPositionBase)
            MyBase.New(groupInterface_, name, layerInfo, viewPosition)
        
        End Sub
    

        Public Overridable Overloads Function getMultiplayerBehavior() As MultiplayerBehavior
        Return MultiplayerBehavior.f_NULL_MULTIPLAYER_BEHAVIOR
        End Function
    

        Public Overridable Overloads Sub setPingInfo(ByVal show As Boolean)
        End Sub
    

        Public Overridable Overloads Sub setFiring(ByVal firing As Short)
        End Sub
    

        Public Overridable Overloads Function getFiring() As Short
        Return 0
        End Function

        Private Function jimpl_MultiPlayerGameLayerInterface_getMultiplayerBehavior_1() As MultiplayerBehavior Implements MultiPlayerGameLayerInterface.getMultiplayerBehavior
            Return Me.getMultiplayerBehavior()
        End Function
    End Class

End Namespace

