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

    Public Class GameInfoCopyFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstanceMaxLevel(ByVal gameInfo_ As GameInfo, ByVal maxLevel As Integer) As GameInfo
        Return New GameInfo(gameInfo_.getGameType(), gameInfo_.getGameMode(), gameInfo_.getPlayerType(), maxLevel, gameInfo_.getCurrentLevel())
        End Function
    

        Public Shared Overloads Function getInstance(ByVal gameInfo_ As GameInfo) As GameInfo
        Return New GameInfo(gameInfo_.getGameType(), gameInfo_.getGameMode(), gameInfo_.getPlayerType(), gameInfo_.getHighestLevel(), gameInfo_.getCurrentLevel())
        End Function
    End Class

End Namespace

