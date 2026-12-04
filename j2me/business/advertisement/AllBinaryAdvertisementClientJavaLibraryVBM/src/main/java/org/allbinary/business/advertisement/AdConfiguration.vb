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

    Public Class AdConfiguration
        Public f_INNERACTIVE As String
        Public f_LEADBOLT As String
        Public f_ADMOB As String
    

        Public Sub New(ByVal advertIdArray As Object())
        Me.f_INNERACTIVE = CType(advertIdArray(0), String)
        Me.f_ADMOB = CType(advertIdArray(1), String)
        Me.f_LEADBOLT = CType(advertIdArray(2), String)
        End Sub
    

        Public Overridable Overloads Function getValidAdSpots() As Direction()
        Return New Direction((0) - 1) {}
        End Function
    

        Public Overridable Overloads Sub process(ByVal gameState_ As GameState)
        End Sub
    

        Public Overridable Overloads Sub processDemo(ByVal state As Integer)
        End Sub
    

        Public Overridable Overloads Sub setShowAds()
        End Sub
    

        Public Overridable Overloads Sub setToggleAds(ByVal showAds As Boolean)
        End Sub
    

        Public Overridable Overloads Function isShowAds() As Boolean
        Return True
        End Function
    End Class

End Namespace

